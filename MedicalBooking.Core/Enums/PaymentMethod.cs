using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Enums;

/// <summary>
/// Phương thức thanh toán.
/// </summary>
public enum PaymentMethod
{
    /// <summary>Tiền mặt</summary>
    [Display(Name = "Tiền mặt")]
    Cash = 0,

    /// <summary>Chuyển khoản ngân hàng</summary>
    [Display(Name = "Chuyển khoản ngân hàng")]
    BankTransfer = 1,

    /// <summary>Thẻ tín dụng / ghi nợ</summary>
    [Display(Name = "Thẻ tín dụng / ghi nợ")]
    CreditCard = 2,

    /// <summary>Ví điện tử MoMo</summary>
    [Display(Name = "MoMo")]
    MoMo = 3,

    /// <summary>Ví điện tử VNPay</summary>
    [Display(Name = "VNPay")]
    VNPay = 4,

    /// <summary>Ví điện tử ZaloPay</summary>
    [Display(Name = "ZaloPay")]
    ZaloPay = 5
}
