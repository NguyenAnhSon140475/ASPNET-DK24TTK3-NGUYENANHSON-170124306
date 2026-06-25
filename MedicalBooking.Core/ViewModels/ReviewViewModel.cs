using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị đánh giá của bệnh nhân.
/// </summary>
public class ReviewViewModel
{
    /// <summary>
    /// Mã đánh giá.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tên bệnh nhân đánh giá.
    /// </summary>
    public string PatientName { get; set; } = string.Empty;

    /// <summary>
    /// Ảnh đại diện bệnh nhân.
    /// </summary>
    public string? PatientAvatarUrl { get; set; }

    /// <summary>
    /// Điểm đánh giá (1 – 5).
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Nội dung bình luận.
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// Trạng thái kiểm duyệt.
    /// </summary>
    public ReviewStatus Status { get; set; }

    /// <summary>
    /// Ngày tạo đánh giá.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Tên bác sĩ được đánh giá.
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;
}
