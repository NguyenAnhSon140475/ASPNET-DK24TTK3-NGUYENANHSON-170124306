using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo lịch làm việc cho bác sĩ.
/// </summary>
public class CreateDoctorScheduleDto
{
    /// <summary>
    /// Mã hồ sơ bác sĩ.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Bác sĩ")]
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// Ngày làm việc.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Ngày làm việc")]
    public DateTime Date { get; set; }

    /// <summary>
    /// Giờ bắt đầu.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Giờ bắt đầu")]
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// Giờ kết thúc.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Giờ kết thúc")]
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Thời lượng mỗi slot (phút). Mặc định 30 phút.
    /// </summary>
    [Range(5, 180, ErrorMessage = "{0} phải từ {1} đến {2} phút.")]
    [Display(Name = "Thời lượng slot")]
    public int SlotDurationMinutes { get; set; } = 30;

    /// <summary>
    /// Số bệnh nhân tối đa mỗi slot. Mặc định 1.
    /// </summary>
    [Range(1, 20, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Số bệnh nhân tối đa mỗi slot")]
    public int MaxPatientsPerSlot { get; set; } = 1;
}
