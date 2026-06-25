namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface xử lý thanh toán và hoàn tiền.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Tạo URL thanh toán VNPay cho lịch hẹn.
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <param name="ipAddress">Địa chỉ IP của người dùng.</param>
    /// <returns>URL chuyển hướng đến cổng thanh toán VNPay.</returns>
    Task<string> CreateVNPayUrlAsync(int appointmentId, string ipAddress);

    /// <summary>
    /// Xử lý callback từ VNPay sau khi thanh toán.
    /// </summary>
    /// <param name="vnpayData">Dữ liệu callback từ VNPay.</param>
    /// <returns>True nếu thanh toán thành công.</returns>
    Task<bool> ProcessVNPayCallbackAsync(Dictionary<string, string> vnpayData);

    /// <summary>
    /// Xác nhận thanh toán COD (thanh toán khi khám).
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <returns>True nếu xác nhận thành công.</returns>
    Task<bool> ConfirmCODAsync(int appointmentId);

    /// <summary>
    /// Hoàn tiền cho thanh toán.
    /// </summary>
    /// <param name="paymentId">ID thanh toán.</param>
    /// <param name="reason">Lý do hoàn tiền.</param>
    /// <returns>True nếu hoàn tiền thành công.</returns>
    Task<bool> RefundPaymentAsync(int paymentId, string reason);

    /// <summary>
    /// Tạo hóa đơn PDF cho thanh toán.
    /// </summary>
    /// <param name="paymentId">ID thanh toán.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> GenerateInvoicePdfAsync(int paymentId);
}
