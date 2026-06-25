using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý mã giảm giá: tạo, xác thực, áp dụng, cập nhật và xóa.
/// </summary>
public class DiscountCodeService : IDiscountCodeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DiscountCodeService> _logger;

    /// <summary>
    /// Khởi tạo DiscountCodeService.
    /// </summary>
    /// <param name="unitOfWork">Unit of Work.</param>
    /// <param name="logger">Logger.</param>
    public DiscountCodeService(IUnitOfWork unitOfWork, ILogger<DiscountCodeService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<DiscountCodeViewModel?> ValidateCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;

        var now = DateTime.UtcNow;

        var discount = await _unitOfWork.Repository<DiscountCode>()
            .Query()
            .FirstOrDefaultAsync(d =>
                d.Code == code.Trim().ToUpper() &&
                d.IsActive &&
                d.ValidFrom <= now &&
                d.ValidTo >= now &&
                d.CurrentUses < d.MaxUses);

        if (discount == null)
        {
            _logger.LogInformation("Mã giảm giá không hợp lệ hoặc đã hết hạn: {Code}", code);
            return null;
        }

        return MapToViewModel(discount);
    }

    /// <inheritdoc />
    public async Task<decimal> ApplyDiscountAsync(string code, decimal originalAmount)
    {
        var discount = await _unitOfWork.Repository<DiscountCode>()
            .Query()
            .FirstOrDefaultAsync(d =>
                d.Code == code.Trim().ToUpper() &&
                d.IsActive &&
                d.ValidFrom <= DateTime.UtcNow &&
                d.ValidTo >= DateTime.UtcNow &&
                d.CurrentUses < d.MaxUses);

        if (discount == null)
        {
            _logger.LogWarning("Mã giảm giá {Code} không hợp lệ khi áp dụng.", code);
            return originalAmount;
        }

        decimal discountedAmount;

        if (discount.DiscountPercent > 0)
        {
            // Percentage discount takes priority
            var reduction = originalAmount * (discount.DiscountPercent / 100m);
            discountedAmount = Math.Max(0, originalAmount - reduction);
        }
        else
        {
            // Fixed amount discount
            discountedAmount = Math.Max(0, originalAmount - discount.DiscountAmount);
        }

        // Increment usage count
        discount.CurrentUses++;
        await _unitOfWork.Repository<DiscountCode>().UpdateAsync(discount);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Mã giảm giá {Code} đã được áp dụng. Số tiền gốc: {Original}, Sau giảm: {Discounted}.",
            code, originalAmount, discountedAmount);

        return discountedAmount;
    }

    /// <inheritdoc />
    public async Task<DiscountCodeViewModel> CreateCodeAsync(CreateDiscountCodeDto dto)
    {
        var code = new DiscountCode
        {
            Code = dto.Code.Trim().ToUpper(),
            DiscountPercent = dto.DiscountPercent,
            DiscountAmount = dto.DiscountAmount,
            MaxUses = dto.MaxUses,
            CurrentUses = 0,
            ValidFrom = dto.ValidFrom,
            ValidTo = dto.ValidTo,
            IsActive = true
        };

        var created = await _unitOfWork.Repository<DiscountCode>().AddAsync(code);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Mã giảm giá {Code} đã được tạo với ID {Id}.", created.Code, created.Id);

        return MapToViewModel(created);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateCodeAsync(int id, UpdateDiscountCodeDto dto)
    {
        var code = await _unitOfWork.Repository<DiscountCode>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (code == null)
        {
            _logger.LogWarning("Không tìm thấy mã giảm giá với ID {Id}.", id);
            return false;
        }

        // Partial update
        if (dto.DiscountPercent.HasValue) code.DiscountPercent = dto.DiscountPercent.Value;
        if (dto.DiscountAmount.HasValue) code.DiscountAmount = dto.DiscountAmount.Value;
        if (dto.MaxUses.HasValue) code.MaxUses = dto.MaxUses.Value;
        if (dto.ValidFrom.HasValue) code.ValidFrom = dto.ValidFrom.Value;
        if (dto.ValidTo.HasValue) code.ValidTo = dto.ValidTo.Value;

        await _unitOfWork.Repository<DiscountCode>().UpdateAsync(code);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Mã giảm giá {Id} đã được cập nhật.", id);
        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DiscountCodeViewModel>> GetAllCodesAsync()
    {
        var codes = await _unitOfWork.Repository<DiscountCode>()
            .Query()
            .OrderBy(d => d.Code)
            .ToListAsync();

        return codes.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteCodeAsync(int id)
    {
        var code = await _unitOfWork.Repository<DiscountCode>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (code == null)
        {
            _logger.LogWarning("Không tìm thấy mã giảm giá với ID {Id} để xóa.", id);
            return false;
        }

        // Soft delete via IsActive flag
        code.IsActive = false;

        await _unitOfWork.Repository<DiscountCode>().UpdateAsync(code);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Mã giảm giá {Id} ({Code}) đã bị vô hiệu hóa.", id, code.Code);
        return true;
    }

    // ─── Private Helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Ánh xạ entity DiscountCode sang DiscountCodeViewModel.
    /// </summary>
    private static DiscountCodeViewModel MapToViewModel(DiscountCode discount) => new()
    {
        Id = discount.Id,
        Code = discount.Code,
        DiscountPercent = discount.DiscountPercent,
        DiscountAmount = discount.DiscountAmount,
        MaxUses = discount.MaxUses,
        CurrentUses = discount.CurrentUses,
        ValidFrom = discount.ValidFrom,
        ValidTo = discount.ValidTo,
        IsActive = discount.IsActive
    };
}
