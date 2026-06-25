using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý mã giảm giá.
/// </summary>
public interface IDiscountCodeService
{
    /// <summary>
    /// Kiểm tra và xác thực mã giảm giá.
    /// </summary>
    /// <param name="code">Mã giảm giá.</param>
    /// <returns>Thông tin mã giảm giá nếu hợp lệ, null nếu không hợp lệ.</returns>
    Task<DiscountCodeViewModel?> ValidateCodeAsync(string code);

    /// <summary>
    /// Áp dụng mã giảm giá và tính số tiền sau khi giảm.
    /// </summary>
    /// <param name="code">Mã giảm giá.</param>
    /// <param name="originalAmount">Số tiền gốc.</param>
    /// <returns>Số tiền sau khi áp dụng giảm giá.</returns>
    Task<decimal> ApplyDiscountAsync(string code, decimal originalAmount);

    /// <summary>
    /// Tạo mã giảm giá mới.
    /// </summary>
    /// <param name="dto">Dữ liệu tạo mã giảm giá.</param>
    /// <returns>Mã giảm giá vừa tạo.</returns>
    Task<DiscountCodeViewModel> CreateCodeAsync(CreateDiscountCodeDto dto);

    /// <summary>
    /// Cập nhật mã giảm giá.
    /// </summary>
    /// <param name="id">ID mã giảm giá.</param>
    /// <param name="dto">Dữ liệu cập nhật.</param>
    /// <returns>True nếu cập nhật thành công.</returns>
    Task<bool> UpdateCodeAsync(int id, UpdateDiscountCodeDto dto);

    /// <summary>
    /// Lấy danh sách tất cả mã giảm giá.
    /// </summary>
    /// <returns>Danh sách mã giảm giá.</returns>
    Task<IEnumerable<DiscountCodeViewModel>> GetAllCodesAsync();

    /// <summary>
    /// Xóa mã giảm giá.
    /// </summary>
    /// <param name="id">ID mã giảm giá.</param>
    /// <returns>True nếu xóa thành công.</returns>
    Task<bool> DeleteCodeAsync(int id);
}
