using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Enums;

/// <summary>
/// Trạng thái đánh giá từ bệnh nhân.
/// </summary>
public enum ReviewStatus
{
    /// <summary>Chờ duyệt</summary>
    [Display(Name = "Chờ duyệt")]
    Pending = 0,

    /// <summary>Đã duyệt</summary>
    [Display(Name = "Đã duyệt")]
    Approved = 1,

    /// <summary>Bị từ chối</summary>
    [Display(Name = "Bị từ chối")]
    Rejected = 2
}
