using System;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Jobs;

/// <summary>
/// Job nhắc nhở lịch hẹn sắp tới.
/// </summary>
public class RemindAppointmentJob
{
    public async Task ExecuteAsync()
    {
        // Logic to remind appointments
        Console.WriteLine("RemindAppointmentJob is running...");
        await Task.CompletedTask;
    }
}
