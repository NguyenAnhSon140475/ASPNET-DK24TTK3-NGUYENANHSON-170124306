using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Enums;

/// <summary>
/// Trạng thái thanh toán.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Chờ thanh toán</summary>
    [Display(Name = "Chờ thanh toán")]
    Pending = 0,

    /// <summary>Đã thanh toán</summary>
    [Display(Name = "Đã thanh toán")]
    Paid = 1,

    /// <summary>Thanh toán thất bại</summary>
    [Display(Name = "Thanh toán thất bại")]
    Failed = 2,

    /// <summary>Đã hoàn tiền</summary>
    [Display(Name = "Đã hoàn tiền")]
    Refunded = 3
}
