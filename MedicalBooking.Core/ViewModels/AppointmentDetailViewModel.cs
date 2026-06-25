using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị chi tiết cuộc hẹn khám bệnh.
/// </summary>
public class AppointmentDetailViewModel : AppointmentListViewModel
{

    // ── Extended detail fields ──

    /// <summary>
    /// Triệu chứng bệnh nhân mô tả.
    /// </summary>
    public string? Symptoms { get; set; }

    /// <summary>
    /// Số thẻ bảo hiểm y tế.
    /// </summary>
    public string? InsuranceNumber { get; set; }

    /// <summary>
    /// Tỷ lệ bảo hiểm chi trả (%).
    /// </summary>
    public decimal InsuranceCoverage { get; set; }

    /// <summary>
    /// Số tiền bảo hiểm chi trả.
    /// </summary>
    public decimal InsurancePays { get; set; }

    /// <summary>
    /// Ghi chú thêm.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Địa chỉ phòng khám.
    /// </summary>
    public string ClinicAddress { get; set; } = string.Empty;

    /// <summary>
    /// Ảnh đại diện bác sĩ.
    /// </summary>
    public string DoctorAvatarUrl { get; set; } = string.Empty;

    /// <summary>
    /// Trạng thái thanh toán.
    /// </summary>
    public PaymentStatus? PaymentStatus { get; set; }

    /// <summary>
    /// Mã giao dịch thanh toán.
    /// </summary>
    public string? PaymentTransactionId { get; set; }

    /// <summary>
    /// Thời điểm hoàn thành cuộc hẹn.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Hồ sơ bệnh án liên quan.
    /// </summary>
    public IEnumerable<MedicalRecordViewModel>? MedicalRecords { get; set; }

    /// <summary>
    /// Đơn thuốc liên quan.
    /// </summary>
    public IEnumerable<PrescriptionViewModel>? Prescriptions { get; set; }
}
