namespace MedicalBooking.Core.Interfaces;

/// <summary>
/// Unit of Work interface quản lý transaction và điều phối các repository.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Lấy repository cho kiểu entity chỉ định.
    /// </summary>
    /// <typeparam name="T">Kiểu entity, phải là class.</typeparam>
    /// <returns>Instance của <see cref="IRepository{T}"/>.</returns>
    IRepository<T> Repository<T>() where T : class;

    /// <summary>
    /// Lưu tất cả thay đổi vào database.
    /// </summary>
    /// <returns>Số lượng bản ghi bị ảnh hưởng.</returns>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Bắt đầu một transaction mới.
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commit transaction hiện tại.
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Rollback transaction hiện tại.
    /// </summary>
    Task RollbackTransactionAsync();
}
