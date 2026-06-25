namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị hồ sơ bệnh án.
/// </summary>
public class MedicalRecordViewModel
{
    /// <summary>
    /// Mã hồ sơ bệnh án.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mã cuộc hẹn liên quan.
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Chẩn đoán.
    /// </summary>
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>
    /// Kết quả khám lâm sàng.
    /// </summary>
    public string? Examination { get; set; }

    /// <summary>
    /// Kết quả xét nghiệm.
    /// </summary>
    public string? LabResults { get; set; }

    /// <summary>
    /// Khuyến nghị / hướng dẫn.
    /// </summary>
    public string? Recommendations { get; set; }

    /// <summary>
    /// Hồ sơ có bảo mật đặc biệt hay không.
    /// </summary>
    public bool IsConfidential { get; set; }

    /// <summary>
    /// Ngày tạo hồ sơ.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
