using MedicalBooking.Core.Interfaces.Services;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ tạo các tài liệu PDF.
/// </summary>
public class PdfService : IPdfService
{
    public Task<byte[]> GenerateInvoiceAsync(int appointmentId)
    {
        // Mock PDF generation
        return Task.FromResult(new byte[0]);
    }

    public Task<byte[]> GenerateReferralLetterAsync(int appointmentId)
    {
        // Mock PDF generation
        return Task.FromResult(new byte[0]);
    }

    public Task<byte[]> GenerateMedicalRecordPdfAsync(int recordId)
    {
        // Mock PDF generation
        return Task.FromResult(new byte[0]);
    }

    public Task<byte[]> GeneratePrescriptionPdfAsync(int prescriptionId)
    {
        // Mock PDF generation
        return Task.FromResult(new byte[0]);
    }
}
