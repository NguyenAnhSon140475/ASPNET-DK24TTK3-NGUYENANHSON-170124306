using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý đánh giá bác sĩ: tạo, duyệt, từ chối và tính điểm trung bình.
/// </summary>
public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReviewService> _logger;

    /// <summary>
    /// Khởi tạo ReviewService.
    /// </summary>
    /// <param name="unitOfWork">Unit of Work.</param>
    /// <param name="logger">Logger.</param>
    public ReviewService(IUnitOfWork unitOfWork, ILogger<ReviewService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ReviewViewModel> CreateReviewAsync(CreateReviewDto dto)
    {
        var review = new Review
        {
            AppointmentId = dto.AppointmentId,
            PatientId = dto.PatientId,
            DoctorProfileId = dto.DoctorProfileId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            Status = ReviewStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _unitOfWork.Repository<Review>().AddAsync(review);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Đánh giá {ReviewId} được tạo bởi bệnh nhân {PatientId} cho bác sĩ {DoctorProfileId}.",
            created.Id, dto.PatientId, dto.DoctorProfileId);

        // Return enriched view model
        return await BuildViewModelAsync(created.Id)
               ?? throw new InvalidOperationException("Không thể tải đánh giá vừa tạo.");
    }

    /// <inheritdoc />
    public async Task<bool> ApproveReviewAsync(int id)
    {
        var review = await _unitOfWork.Repository<Review>()
            .Query()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null)
        {
            _logger.LogWarning("Không tìm thấy đánh giá {ReviewId} để duyệt.", id);
            return false;
        }

        review.Status = ReviewStatus.Approved;

        await _unitOfWork.Repository<Review>().UpdateAsync(review);
        await _unitOfWork.SaveChangesAsync();

        // Update the doctor's cached average rating
        await RecalculateDoctorRatingAsync(review.DoctorProfileId);

        _logger.LogInformation("Đánh giá {ReviewId} đã được duyệt.", id);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> RejectReviewAsync(int id, string reason)
    {
        var review = await _unitOfWork.Repository<Review>()
            .Query()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null)
        {
            _logger.LogWarning("Không tìm thấy đánh giá {ReviewId} để từ chối.", id);
            return false;
        }

        review.Status = ReviewStatus.Rejected;
        // Store the rejection reason in the Comment field (prefixed) or use a separate property if available
        review.Comment = string.IsNullOrWhiteSpace(reason)
            ? review.Comment
            : $"[Từ chối: {reason}] {review.Comment}";

        await _unitOfWork.Repository<Review>().UpdateAsync(review);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Đánh giá {ReviewId} đã bị từ chối. Lý do: {Reason}", id, reason);
        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ReviewViewModel>> GetByDoctorAsync(int doctorProfileId)
    {
        var reviews = await _unitOfWork.Repository<Review>()
            .Query()
            .Include(r => r.Patient)
            .Include(r => r.Doctor).ThenInclude(d => d.User)
            .Where(r => r.DoctorProfileId == doctorProfileId && r.Status == ReviewStatus.Approved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return reviews.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ReviewViewModel>> GetByAppointmentAsync(int appointmentId)
    {
        var reviews = await _unitOfWork.Repository<Review>()
            .Query()
            .Include(r => r.Patient)
            .Include(r => r.Doctor).ThenInclude(d => d.User)
            .Where(r => r.AppointmentId == appointmentId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return reviews.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ReviewViewModel>> GetPendingReviewsAsync()
    {
        var reviews = await _unitOfWork.Repository<Review>()
            .Query()
            .Include(r => r.Patient)
            .Include(r => r.Doctor).ThenInclude(d => d.User)
            .Where(r => r.Status == ReviewStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        return reviews.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<double> GetAverageRatingAsync(int doctorProfileId)
    {
        var ratings = await _unitOfWork.Repository<Review>()
            .Query()
            .Where(r => r.DoctorProfileId == doctorProfileId && r.Status == ReviewStatus.Approved)
            .Select(r => (double)r.Rating)
            .ToListAsync();

        return ratings.Count == 0 ? 0.0 : ratings.Average();
    }

    // ─── Private Helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Tính lại điểm trung bình và cập nhật vào DoctorProfile sau khi duyệt đánh giá.
    /// </summary>
    private async Task RecalculateDoctorRatingAsync(int doctorProfileId)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == doctorProfileId);

        if (doctor == null) return;

        var approvedReviews = await _unitOfWork.Repository<Review>()
            .Query()
            .Where(r => r.DoctorProfileId == doctorProfileId && r.Status == ReviewStatus.Approved)
            .ToListAsync();

        doctor.TotalReviews = approvedReviews.Count;
        doctor.AverageRating = approvedReviews.Count > 0
            ? approvedReviews.Average(r => r.Rating)
            : 0.0;
        doctor.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(doctor);
        await _unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// Nạp đánh giá kèm navigation properties để xây dựng ViewModel.
    /// </summary>
    private async Task<ReviewViewModel?> BuildViewModelAsync(int reviewId)
    {
        var review = await _unitOfWork.Repository<Review>()
            .Query()
            .Include(r => r.Patient)
            .Include(r => r.Doctor).ThenInclude(d => d.User)
            .FirstOrDefaultAsync(r => r.Id == reviewId);

        return review == null ? null : MapToViewModel(review);
    }

    /// <summary>
    /// Ánh xạ entity Review sang ReviewViewModel.
    /// </summary>
    private static ReviewViewModel MapToViewModel(Review review) => new()
    {
        Id = review.Id,
        PatientName = review.Patient?.FullName ?? "Ẩn danh",
        PatientAvatarUrl = review.Patient?.AvatarUrl,
        Rating = review.Rating,
        Comment = review.Comment,
        Status = review.Status,
        CreatedAt = review.CreatedAt,
        DoctorName = review.Doctor?.User?.FullName ?? string.Empty
    };
}
