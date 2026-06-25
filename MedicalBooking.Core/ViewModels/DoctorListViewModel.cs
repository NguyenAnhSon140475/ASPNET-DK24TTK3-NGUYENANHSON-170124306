namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị thông tin bác sĩ trong danh sách.
/// </summary>
public class DoctorListViewModel
{
    /// <summary>
    /// Mã hồ sơ bác sĩ.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Họ và tên đầy đủ của bác sĩ.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Chuyên khoa.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Đường dẫn ảnh đại diện.
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Phí tư vấn / khám bệnh.
    /// </summary>
    public decimal ConsultationFee { get; set; }

    /// <summary>
    /// Số năm kinh nghiệm.
    /// </summary>
    public int YearsOfExperience { get; set; }

    /// <summary>
    /// Điểm đánh giá trung bình (0 – 5).
    /// </summary>
    public double AverageRating { get; set; }

    /// <summary>
    /// Tổng số lượt đánh giá.
    /// </summary>
    public int TotalReviews { get; set; }

    /// <summary>
    /// Tên phòng khám chính.
    /// </summary>
    public string ClinicName { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ phòng khám chính.
    /// </summary>
    public string ClinicAddress { get; set; } = string.Empty;

    /// <summary>
    /// Bác sĩ đã được xác minh hay chưa.
    /// </summary>
    public bool IsVerified { get; set; }

    /// <summary>
    /// Các bệnh / triệu chứng điều trị.
    /// </summary>
    public string? TreatedDiseases { get; set; }
}
