using System;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Jobs;

/// <summary>
/// Job tự động hủy lịch hẹn khi không đến (No-Show).
/// </summary>
public class AutoCancelNoShowJob
{
    public async Task ExecuteAsync()
    {
        // Logic to auto-cancel no-show appointments
        Console.WriteLine("AutoCancelNoShowJob is running...");
        await Task.CompletedTask;
    }
}
