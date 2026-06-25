using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Lịch hẹn khám bệnh giữa bệnh nhân và bác sĩ.
/// Đây là thực thể trung tâm của toàn bộ hệ thống.
/// </summary>
public class Appointment
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Khóa ngoại tới bệnh nhân (ApplicationUser).
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string PatientId { get; set; } = string.Empty;

    /// <summary>
    /// Khóa ngoại tới hồ sơ bác sĩ.
    /// </summary>
    [Required]
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// Khóa ngoại tới slot thời gian đã chọn.
    /// </summary>
    [Required]
    public int TimeSlotId { get; set; }

    /// <summary>
    /// Khóa ngoại tới phòng khám.
    /// </summary>
    [Required]
    public int ClinicId { get; set; }

    /// <summary>
    /// Triệu chứng / lý do khám bệnh.
    /// </summary>
    [Required(ErrorMessage = "Triệu chứng là bắt buộc.")]
    [MaxLength(2000, ErrorMessage = "Triệu chứng không được vượt quá 2000 ký tự.")]
    [Display(Name = "Triệu chứng")]
    public string Symptoms { get; set; } = string.Empty;

    /// <summary>
    /// Số thẻ bảo hiểm y tế (nếu có).
    /// </summary>
    [MaxLength(30, ErrorMessage = "Số bảo hiểm không được vượt quá 30 ký tự.")]
    [Display(Name = "Số bảo hiểm y tế")]
    public string? InsuranceNumber { get; set; }

    /// <summary>
    /// Tỷ lệ bảo hiểm chi trả (0-100%).
    /// </summary>
    [Range(0, 100, ErrorMessage = "Tỷ lệ bảo hiểm phải từ 0 đến 100%.")]
    [Column(TypeName = "decimal(5,2)")]
    [Display(Name = "Tỷ lệ bảo hiểm (%)")]
    public decimal InsuranceCoverage { get; set; } = 0;

    /// <summary>
    /// Tổng phí khám (VNĐ).
    /// </summary>
    [Range(0, double.MaxValue, ErrorMessage = "Tổng phí phải lớn hơn hoặc bằng 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tổng phí")]
    public decimal TotalFee { get; set; }

    /// <summary>
    /// Số tiền bệnh nhân phải trả (VNĐ).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Bệnh nhân trả")]
    public decimal PatientPays { get; set; }

    /// <summary>
    /// Số tiền bảo hiểm chi trả (VNĐ).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Bảo hiểm trả")]
    public decimal InsurancePays { get; set; }

    /// <summary>
    /// Trạng thái lịch hẹn.
    /// </summary>
    [Required]
    [Display(Name = "Trạng thái")]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    /// <summary>
    /// Ghi chú bổ sung từ bác sĩ hoặc bệnh nhân.
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Ghi chú không được vượt quá 1000 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    /// <summary>
    /// Khóa ngoại tới mã giảm giá (nếu áp dụng).
    /// </summary>
    public int? DiscountCodeId { get; set; }

    /// <summary>
    /// Thời điểm tạo lịch hẹn (UTC).
    /// </summary>
    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Thời điểm hoàn thành khám (UTC).
    /// </summary>
    [Display(Name = "Ngày hoàn thành")]
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Token đồng thời (optimistic concurrency).
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Bệnh nhân đặt lịch.
    /// </summary>
    [ForeignKey(nameof(PatientId))]
    public ApplicationUser Patient { get; set; } = null!;

    /// <summary>
    /// Bác sĩ phụ trách.
    /// </summary>
    [ForeignKey(nameof(DoctorProfileId))]
    public DoctorProfile Doctor { get; set; } = null!;

    /// <summary>
    /// Slot thời gian đã chọn.
    /// </summary>
    [ForeignKey(nameof(TimeSlotId))]
    public TimeSlot TimeSlot { get; set; } = null!;

    /// <summary>
    /// Phòng khám nơi thực hiện khám.
    /// </summary>
    [ForeignKey(nameof(ClinicId))]
    public Clinic Clinic { get; set; } = null!;

    /// <summary>
    /// Thông tin thanh toán (1-1 relationship).
    /// </summary>
    public Payment? Payment { get; set; }

    /// <summary>
    /// Mã giảm giá đã áp dụng.
    /// </summary>
    [ForeignKey(nameof(DiscountCodeId))]
    public DiscountCode? DiscountCode { get; set; }

    /// <summary>
    /// Danh sách hồ sơ bệnh án cho lịch hẹn này.
    /// </summary>
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    /// <summary>
    /// Danh sách đơn thuốc cho lịch hẹn này.
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
