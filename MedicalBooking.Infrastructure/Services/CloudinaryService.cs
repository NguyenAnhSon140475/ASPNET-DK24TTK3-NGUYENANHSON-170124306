using MedicalBooking.Core.Interfaces.Services;
using System.IO;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý upload và xóa hình ảnh trên Cloudinary.
/// </summary>
public class CloudinaryService : ICloudinaryService
{
    public Task<string> UploadImageAsync(Stream fileStream, string fileName, string folder = "medical")
    {
        // Mock upload
        return Task.FromResult($"https://dummyimage.com/600x400/000/fff&text={fileName}");
    }

    public Task<bool> DeleteImageAsync(string publicId)
    {
        // Mock delete
        return Task.FromResult(true);
    }
}
