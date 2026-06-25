using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Enums;

/// <summary>
/// Trạng thái của lịch hẹn khám bệnh.
/// </summary>
public enum AppointmentStatus
{
    /// <summary>Chờ xác nhận</summary>
    [Display(Name = "Chờ xác nhận")]
    Pending = 0,

    /// <summary>Đã xác nhận</summary>
    [Display(Name = "Đã xác nhận")]
    Confirmed = 1,

    /// <summary>Đang khám</summary>
    [Display(Name = "Đang khám")]
    InProgress = 2,

    /// <summary>Hoàn thành</summary>
    [Display(Name = "Hoàn thành")]
    Completed = 3,

    /// <summary>Đã hủy</summary>
    [Display(Name = "Đã hủy")]
    Cancelled = 4,

    /// <summary>Không đến</summary>
    [Display(Name = "Không đến")]
    NoShow = 5
}
