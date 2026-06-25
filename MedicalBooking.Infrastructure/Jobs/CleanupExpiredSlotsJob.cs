using System;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Jobs;

/// <summary>
/// Job dọn dẹp các slot trống đã hết hạn.
/// </summary>
public class CleanupExpiredSlotsJob
{
    public async Task ExecuteAsync()
    {
        // Logic to cleanup expired slots
        Console.WriteLine("CleanupExpiredSlotsJob is running...");
        await Task.CompletedTask;
    }
}
