namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị chi tiết hồ sơ bác sĩ.
/// </summary>
public class DoctorProfileViewModel : DoctorListViewModel
{

    // ── Extended profile fields ──

    /// <summary>
    /// Tiểu sử / giới thiệu bác sĩ.
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Trình độ học vấn.
    /// </summary>
    public string? Education { get; set; }

    /// <summary>
    /// Số giấy phép hành nghề.
    /// </summary>
    public string? LicenseNumber { get; set; }

    /// <summary>
    /// Đường dẫn chứng chỉ / bằng cấp.
    /// </summary>
    public string? CertificationUrl { get; set; }

    /// <summary>
    /// Phí tư vấn tính theo phút.
    /// </summary>
    public decimal ConsultationFeePerMinute { get; set; }

    /// <summary>
    /// Danh sách lịch làm việc.
    /// </summary>
    public IEnumerable<DoctorScheduleViewModel> Schedules { get; set; } = Enumerable.Empty<DoctorScheduleViewModel>();

    /// <summary>
    /// Các đánh giá gần đây.
    /// </summary>
    public IEnumerable<ReviewViewModel> RecentReviews { get; set; } = Enumerable.Empty<ReviewViewModel>();

    /// <summary>
    /// Danh sách phòng khám liên kết.
    /// </summary>
    public IEnumerable<ClinicViewModel> Clinics { get; set; } = Enumerable.Empty<ClinicViewModel>();
}
