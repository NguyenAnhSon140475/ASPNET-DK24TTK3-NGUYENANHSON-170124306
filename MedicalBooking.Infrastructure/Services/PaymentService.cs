using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Payment service handling VNPay sandbox integration, COD confirmation, and refunds.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        ILogger<PaymentService> logger)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Create a VNPay payment URL for sandbox environment.
    /// </summary>
    public async Task<string> CreateVNPayUrlAsync(int appointmentId, string ipAddress)
    {
        var appointment = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Payment)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            throw new InvalidOperationException("Không tìm thấy lịch hẹn.");

        // Create payment record if not exists
        var payment = appointment.Payment;
        if (payment == null)
        {
            payment = new Payment
            {
                AppointmentId = appointmentId,
                Amount = appointment.PatientPays,
                Method = PaymentMethod.VNPay,
                Status = PaymentStatus.Pending,
                InvoiceNumber = GenerateInvoiceNumber(),
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Repository<Payment>().AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();
        }

        // Build VNPay URL
        var vnpayConfig = _configuration.GetSection("VNPay");
        var vnp_TmnCode = vnpayConfig["TmnCode"] ?? string.Empty;
        var vnp_HashSecret = vnpayConfig["HashSecret"] ?? string.Empty;
        var vnp_Url = vnpayConfig["Url"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        var vnp_ReturnUrl = vnpayConfig["ReturnUrl"] ?? string.Empty;

        var vnpay = new SortedList<string, string>
        {
            { "vnp_Version", vnpayConfig["Version"] ?? "2.1.0" },
            { "vnp_Command", vnpayConfig["Command"] ?? "pay" },
            { "vnp_TmnCode", vnp_TmnCode },
            { "vnp_Amount", ((long)(payment.Amount * 100)).ToString() },
            { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") },
            { "vnp_CurrCode", "VND" },
            { "vnp_IpAddr", ipAddress },
            { "vnp_Locale", "vn" },
            { "vnp_OrderInfo", $"Thanh toan lich kham benh #{appointmentId}" },
            { "vnp_OrderType", "healthcare" },
            { "vnp_ReturnUrl", vnp_ReturnUrl },
            { "vnp_TxnRef", $"{appointmentId}_{DateTime.Now.Ticks}" }
        };

        // Build query string and hash
        var queryString = BuildVnPayQueryString(vnpay);
        var signData = string.Join("&", vnpay.Select(kv => $"{kv.Key}={WebUtility.UrlEncode(kv.Value)}"));
        var vnp_SecureHash = HmacSHA512(vnp_HashSecret, signData);

        var paymentUrl = $"{vnp_Url}?{queryString}&vnp_SecureHash={vnp_SecureHash}";

        _logger.LogInformation(
            "VNPay payment URL created for appointment {AppointmentId}, amount {Amount}",
            appointmentId, payment.Amount);

        return paymentUrl;
    }

    /// <summary>
    /// Process VNPay IPN callback to confirm payment.
    /// </summary>
    public async Task<bool> ProcessVNPayCallbackAsync(Dictionary<string, string> vnpayData)
    {
        try
        {
            var vnp_HashSecret = _configuration["VNPay:HashSecret"] ?? string.Empty;

            // Verify checksum
            var vnp_SecureHash = vnpayData.GetValueOrDefault("vnp_SecureHash", string.Empty);
            var dataToHash = vnpayData
                .Where(kv => kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                .OrderBy(kv => kv.Key)
                .Select(kv => $"{kv.Key}={kv.Value}")
                .Aggregate((a, b) => $"{a}&{b}");

            var computedHash = HmacSHA512(vnp_HashSecret, dataToHash);

            if (!string.Equals(vnp_SecureHash, computedHash, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("VNPay callback: Invalid checksum");
                return false;
            }

            var vnp_ResponseCode = vnpayData.GetValueOrDefault("vnp_ResponseCode", string.Empty);
            var vnp_TxnRef = vnpayData.GetValueOrDefault("vnp_TxnRef", string.Empty);
            var vnp_TransactionNo = vnpayData.GetValueOrDefault("vnp_TransactionNo", string.Empty);

            // Extract appointment ID from TxnRef (format: appointmentId_ticks)
            var appointmentIdStr = vnp_TxnRef.Split('_').FirstOrDefault();
            if (!int.TryParse(appointmentIdStr, out var appointmentId))
            {
                _logger.LogWarning("VNPay callback: Invalid TxnRef format: {TxnRef}", vnp_TxnRef);
                return false;
            }

            var payment = await _unitOfWork.Repository<Payment>()
                .Query()
                .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);

            if (payment == null)
            {
                _logger.LogWarning("VNPay callback: Payment not found for appointment {AppointmentId}", appointmentId);
                return false;
            }

            if (vnp_ResponseCode == "00") // Success
            {
                payment.Status = PaymentStatus.Paid;
                payment.TransactionId = vnp_TransactionNo;
                payment.PaidAt = DateTime.UtcNow;

                // Update appointment status to Confirmed
                var appointment = await _unitOfWork.Repository<Appointment>()
                    .Query()
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment != null)
                {
                    appointment.Status = AppointmentStatus.Confirmed;
                    await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
                }

                _logger.LogInformation(
                    "VNPay payment successful. Appointment: {AppointmentId}, Transaction: {TransactionNo}",
                    appointmentId, vnp_TransactionNo);
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                _logger.LogWarning(
                    "VNPay payment failed. Appointment: {AppointmentId}, ResponseCode: {ResponseCode}",
                    appointmentId, vnp_ResponseCode);
            }

            await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return vnp_ResponseCode == "00";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing VNPay callback");
            return false;
        }
    }

    /// <summary>
    /// Confirm Cash On Delivery payment (receptionist confirms at clinic).
    /// </summary>
    public async Task<bool> ConfirmCODAsync(int appointmentId)
    {
        var appointment = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Payment)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null) return false;

        var payment = appointment.Payment;
        if (payment == null)
        {
            payment = new Payment
            {
                AppointmentId = appointmentId,
                Amount = appointment.PatientPays,
                Method = PaymentMethod.Cash,
                Status = PaymentStatus.Paid,
                PaidAt = DateTime.UtcNow,
                InvoiceNumber = GenerateInvoiceNumber(),
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Repository<Payment>().AddAsync(payment);
        }
        else
        {
            payment.Status = PaymentStatus.Paid;
            payment.Method = PaymentMethod.Cash;
            payment.PaidAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
        }

        appointment.Status = AppointmentStatus.Confirmed;
        await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("COD payment confirmed for appointment {AppointmentId}", appointmentId);
        return true;
    }

    /// <summary>
    /// Process a refund for a payment.
    /// </summary>
    public async Task<bool> RefundPaymentAsync(int paymentId, string reason)
    {
        var payment = await _unitOfWork.Repository<Payment>()
            .Query()
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null || payment.Status != PaymentStatus.Paid)
            return false;

        payment.Status = PaymentStatus.Refunded;
        await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Payment {PaymentId} refunded. Reason: {Reason}", paymentId, reason);

        return true;
    }

    /// <summary>
    /// Generate invoice PDF (placeholder - returns empty bytes, will be implemented with iTextSharp).
    /// </summary>
    public async Task<byte[]> GenerateInvoicePdfAsync(int paymentId)
    {
        // Will be fully implemented in PdfService
        var payment = await _unitOfWork.Repository<Payment>()
            .Query()
            .Include(p => p.Appointment)
                .ThenInclude(a => a.Patient)
            .Include(p => p.Appointment)
                .ThenInclude(a => a.Doctor)
                    .ThenInclude(d => d!.User)
            .Include(p => p.Appointment)
                .ThenInclude(a => a.Clinic)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null)
            throw new InvalidOperationException("Không tìm thấy thông tin thanh toán.");

        return Array.Empty<byte>(); // Delegated to IPdfService
    }

    #region Helper Methods

    private static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
    }

    private static string BuildVnPayQueryString(SortedList<string, string> data)
    {
        return string.Join("&", data.Select(kv =>
            $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));
    }

    private static string HmacSHA512(string key, string data)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }

    #endregion
}
