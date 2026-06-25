namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface tạo các tài liệu PDF (hóa đơn, giấy giới thiệu, hồ sơ bệnh án, đơn thuốc).
/// </summary>
public interface IPdfService
{
    /// <summary>
    /// Tạo hóa đơn thanh toán PDF.
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> GenerateInvoiceAsync(int appointmentId);

    /// <summary>
    /// Tạo giấy giới thiệu chuyển viện PDF.
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> GenerateReferralLetterAsync(int appointmentId);

    /// <summary>
    /// Tạo hồ sơ bệnh án PDF.
    /// </summary>
    /// <param name="recordId">ID hồ sơ bệnh án.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> GenerateMedicalRecordPdfAsync(int recordId);

    /// <summary>
    /// Tạo đơn thuốc PDF.
    /// </summary>
    /// <param name="prescriptionId">ID đơn thuốc.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> GeneratePrescriptionPdfAsync(int prescriptionId);
}
