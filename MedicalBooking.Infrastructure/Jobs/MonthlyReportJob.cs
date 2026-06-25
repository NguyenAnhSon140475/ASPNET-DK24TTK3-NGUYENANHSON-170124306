using System;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Jobs;

/// <summary>
/// Job tạo báo cáo hàng tháng.
/// </summary>
public class MonthlyReportJob
{
    public async Task ExecuteAsync()
    {
        // Logic to generate monthly reports
        Console.WriteLine("MonthlyReportJob is running...");
        await Task.CompletedTask;
    }
}
