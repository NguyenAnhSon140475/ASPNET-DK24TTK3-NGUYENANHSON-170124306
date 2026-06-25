namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý upload và xóa hình ảnh trên Cloudinary.
/// </summary>
public interface ICloudinaryService
{
    /// <summary>
    /// Upload hình ảnh lên Cloudinary.
    /// </summary>
    /// <param name="fileStream">Stream dữ liệu file.</param>
    /// <param name="fileName">Tên file gốc.</param>
    /// <param name="folder">Thư mục trên Cloudinary.</param>
    /// <returns>URL của hình ảnh đã upload.</returns>
    Task<string> UploadImageAsync(Stream fileStream, string fileName, string folder = "medical");

    /// <summary>
    /// Xóa hình ảnh trên Cloudinary.
    /// </summary>
    /// <param name="publicId">Public ID của hình ảnh trên Cloudinary.</param>
    /// <returns>True nếu xóa thành công.</returns>
    Task<bool> DeleteImageAsync(string publicId);
}
