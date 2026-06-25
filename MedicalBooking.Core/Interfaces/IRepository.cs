using System.Linq.Expressions;

namespace MedicalBooking.Core.Interfaces;

/// <summary>
/// Generic repository interface cung cấp các thao tác CRUD cơ bản cho tất cả entity.
/// </summary>
/// <typeparam name="T">Kiểu entity, phải là class.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Lấy entity theo khóa chính.
    /// </summary>
    /// <param name="id">Khóa chính của entity.</param>
    /// <returns>Entity nếu tìm thấy, null nếu không tồn tại.</returns>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Lấy tất cả entity.
    /// </summary>
    /// <returns>Danh sách tất cả entity.</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Tìm kiếm entity theo điều kiện.
    /// </summary>
    /// <param name="predicate">Biểu thức điều kiện lọc.</param>
    /// <returns>Danh sách entity thỏa mãn điều kiện.</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Thêm mới entity.
    /// </summary>
    /// <param name="entity">Entity cần thêm.</param>
    /// <returns>Entity sau khi được thêm vào database.</returns>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Cập nhật entity.
    /// </summary>
    /// <param name="entity">Entity cần cập nhật.</param>
    Task UpdateAsync(T entity);

    /// <summary>
    /// Xóa entity.
    /// </summary>
    /// <param name="entity">Entity cần xóa.</param>
    Task DeleteAsync(T entity);

    /// <summary>
    /// Trả về IQueryable để xây dựng truy vấn linh hoạt với LINQ.
    /// </summary>
    /// <returns>IQueryable của entity.</returns>
    IQueryable<T> Query();
}
