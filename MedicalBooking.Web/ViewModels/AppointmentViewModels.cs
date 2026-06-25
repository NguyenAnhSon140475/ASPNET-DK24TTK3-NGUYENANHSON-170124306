using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Web.ViewModels;

/// <summary>
/// ViewModel tìm kiếm bác sĩ theo nhiều tiêu chí.
/// </summary>
public class DoctorSearchViewModel
{
    /// <summary>Chuyên khoa cần tìm.</summary>
    [Display(Name = "Chuyên khoa")]
    public string? Specialization { get; set; }

    /// <summary>Thành phố / tỉnh thành.</summary>
    [Display(Name = "Thành phố")]
    public string? City { get; set; }

    /// <summary>Phí khám tối đa (VNĐ).</summary>
    [Range(0, double.MaxValue, ErrorMessage = "Phí khám tối đa phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Phí khám tối đa")]
    public decimal? MaxFee { get; set; }

    /// <summary>Từ khóa tìm kiếm (tên bác sĩ, mô tả…).</summary>
    [Display(Name = "Từ khóa")]
    public string? Keyword { get; set; }

    /// <summary>Số trang hiện tại (bắt đầu từ 1).</summary>
    public int Page { get; set; } = 1;
}

/// <summary>
/// ViewModel đặt lịch hẹn từ khung giờ đã chọn.
/// </summary>
public class BookAppointmentViewModel
{
    /// <summary>Mã khung giờ đã chọn.</summary>
    [Required(ErrorMessage = "Vui lòng chọn khung giờ khám.")]
    public int SlotId { get; set; }

    /// <summary>Mã hồ sơ bác sĩ.</summary>
    [Required]
    public int DoctorProfileId { get; set; }

    /// <summary>Mã phòng khám.</summary>
    [Required(ErrorMessage = "Vui lòng chọn phòng khám.")]
    public int ClinicId { get; set; }

    /// <summary>Triệu chứng / lý do khám.</summary>
    [Required(ErrorMessage = "Vui lòng mô tả triệu chứng của bạn.")]
    [MaxLength(2000, ErrorMessage = "Triệu chứng không được vượt quá 2000 ký tự.")]
    [Display(Name = "Triệu chứng / Lý do khám")]
    public string Symptoms { get; set; } = string.Empty;

    /// <summary>Số thẻ bảo hiểm y tế (nếu có).</summary>
    [MaxLength(30, ErrorMessage = "Số bảo hiểm không được vượt quá 30 ký tự.")]
    [Display(Name = "Số bảo hiểm y tế")]
    public string? InsuranceNumber { get; set; }

    /// <summary>Mã giảm giá (nếu có).</summary>
    [MaxLength(50, ErrorMessage = "Mã giảm giá không được vượt quá 50 ký tự.")]
    [Display(Name = "Mã giảm giá")]
    public string? DiscountCode { get; set; }

    // ── Dữ liệu chỉ đọc để hiển thị trên view ──

    /// <summary>Tên bác sĩ (hiển thị).</summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>Chuyên khoa bác sĩ (hiển thị).</summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>Phí khám (hiển thị).</summary>
    public decimal ConsultationFee { get; set; }

    /// <summary>Tên phòng khám (hiển thị).</summary>
    public string ClinicName { get; set; } = string.Empty;

    /// <summary>Ngày giờ khám đã chọn (hiển thị).</summary>
    public DateTime SlotDateTime { get; set; }
}

/// <summary>
/// ViewModel form liên hệ (Contact page).
/// </summary>
public class ContactFormViewModel
{
    /// <summary>Họ và tên người gửi.</summary>
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(200, ErrorMessage = "Họ và tên không được vượt quá 200 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Địa chỉ email người gửi.</summary>
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Số điện thoại (tùy chọn).</summary>
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    /// <summary>Chủ đề / tiêu đề tin nhắn.</summary>
    [Required(ErrorMessage = "Vui lòng nhập chủ đề.")]
    [MaxLength(300, ErrorMessage = "Chủ đề không được vượt quá 300 ký tự.")]
    [Display(Name = "Chủ đề")]
    public string Subject { get; set; } = string.Empty;

    /// <summary>Nội dung tin nhắn.</summary>
    [Required(ErrorMessage = "Vui lòng nhập nội dung tin nhắn.")]
    [MaxLength(3000, ErrorMessage = "Nội dung không được vượt quá 3000 ký tự.")]
    [Display(Name = "Nội dung")]
    public string Message { get; set; } = string.Empty;
}
