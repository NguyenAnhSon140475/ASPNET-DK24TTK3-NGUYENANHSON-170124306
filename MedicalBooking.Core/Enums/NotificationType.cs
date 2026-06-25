using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Enums;

/// <summary>
/// Loại thông báo gửi đến người dùng.
/// </summary>
public enum NotificationType
{
    /// <summary>Thông tin chung</summary>
    [Display(Name = "Thông tin")]
    Info = 0,

    /// <summary>Nhắc lịch hẹn</summary>
    [Display(Name = "Nhắc lịch hẹn")]
    AppointmentReminder = 1,

    /// <summary>Xác nhận lịch hẹn</summary>
    [Display(Name = "Xác nhận lịch hẹn")]
    AppointmentConfirmation = 2,

    /// <summary>Hủy lịch hẹn</summary>
    [Display(Name = "Hủy lịch hẹn")]
    AppointmentCancellation = 3,

    /// <summary>Thanh toán</summary>
    [Display(Name = "Thanh toán")]
    Payment = 4,

    /// <summary>Đánh giá</summary>
    [Display(Name = "Đánh giá")]
    Review = 5,

    /// <summary>Hệ thống</summary>
    [Display(Name = "Hệ thống")]
    System = 6
}
