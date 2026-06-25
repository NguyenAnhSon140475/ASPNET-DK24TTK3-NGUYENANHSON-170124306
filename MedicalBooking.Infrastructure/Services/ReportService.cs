using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ tạo báo cáo và thống kê: doanh thu, lịch hẹn, hiệu suất bác sĩ và dashboard tổng hợp.
/// </summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReportService> _logger;

    /// <summary>
    /// Khởi tạo ReportService.
    /// </summary>
    /// <param name="unitOfWork">Unit of Work.</param>
    /// <param name="logger">Logger.</param>
    public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<RevenueReportViewModel> GetRevenueByMonthAsync(int year)
    {
        // Fetch all paid payments for the given year
        var payments = await _unitOfWork.Repository<Payment>()
            .Query()
            .Where(p => p.Status == PaymentStatus.Paid && p.PaidAt.HasValue && p.PaidAt.Value.Year == year)
            .Select(p => new { p.PaidAt, p.Amount })
            .ToListAsync();

        // Group by month
        var monthlyData = payments
            .GroupBy(p => p.PaidAt!.Value.Month)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

        // Build 12-month sequence (fill missing months with 0)
        var monthlyRevenue = Enumerable.Range(1, 12)
            .Select(m => new MonthlyRevenueItem
            {
                Month = new DateTime(year, m, 1).ToString("MM/yyyy"),
                Amount = monthlyData.TryGetValue(m, out var amount) ? amount : 0m
            })
            .ToList();

        var totalYearRevenue = monthlyRevenue.Sum(m => m.Amount);

        _logger.LogInformation("Đã tạo báo cáo doanh thu năm {Year}. Tổng: {Total:N0} VNĐ.", year, totalYearRevenue);

        return new RevenueReportViewModel
        {
            Year = year,
            MonthlyRevenue = monthlyRevenue,
            TotalYearRevenue = totalYearRevenue
        };
    }

    /// <inheritdoc />
    public async Task<AppointmentStatsViewModel> GetAppointmentStatsAsync(DateTime from, DateTime to)
    {
        var toEnd = to.Date.AddDays(1).AddTicks(-1); // inclusive end of day

        var appointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Where(a => a.CreatedAt >= from.Date && a.CreatedAt <= toEnd)
            .Select(a => a.Status)
            .ToListAsync();

        var total = appointments.Count;
        var completed = appointments.Count(s => s == AppointmentStatus.Completed);
        var cancelled = appointments.Count(s => s == AppointmentStatus.Cancelled);
        var noShow = appointments.Count(s => s == AppointmentStatus.NoShow);

        return new AppointmentStatsViewModel
        {
            TotalAppointments = total,
            CompletedAppointments = completed,
            CancelledAppointments = cancelled,
            NoShowAppointments = noShow,
            CompletionRate = total > 0 ? Math.Round((double)completed / total * 100, 2) : 0,
            CancellationRate = total > 0 ? Math.Round((double)cancelled / total * 100, 2) : 0,
            NoShowRate = total > 0 ? Math.Round((double)noShow / total * 100, 2) : 0
        };
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DoctorPerformanceViewModel>> GetDoctorPerformanceAsync(DateTime from, DateTime to)
    {
        var toEnd = to.Date.AddDays(1).AddTicks(-1);

        // Load appointments with doctor and payment in date range
        var appointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .Include(a => a.Payment)
            .Where(a => a.CreatedAt >= from.Date && a.CreatedAt <= toEnd)
            .ToListAsync();

        var grouped = appointments
            .GroupBy(a => a.DoctorProfileId)
            .Select(g =>
            {
                var doctor = g.First().Doctor;
                var total = g.Count();
                var completed = g.Count(a => a.Status == AppointmentStatus.Completed);
                var noShow = g.Count(a => a.Status == AppointmentStatus.NoShow);
                var revenue = g
                    .Where(a => a.Payment != null && a.Payment.Status == PaymentStatus.Paid)
                    .Sum(a => a.Payment!.Amount);

                return new DoctorPerformanceViewModel
                {
                    DoctorProfileId = g.Key,
                    DoctorName = doctor?.User?.FullName ?? "N/A",
                    Specialization = doctor?.Specialization ?? string.Empty,
                    TotalAppointments = total,
                    CompletedAppointments = completed,
                    Revenue = revenue,
                    AverageRating = doctor?.AverageRating ?? 0,
                    NoShowRate = total > 0 ? Math.Round((double)noShow / total * 100, 2) : 0
                };
            })
            .OrderByDescending(d => d.Revenue)
            .ToList();

        return grouped;
    }

    /// <inheritdoc />
    public async Task<DashboardSummaryViewModel> GetDashboardSummaryAsync()
    {
        var today = DateTime.UtcNow.Date;
        var firstDayOfMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        // Run sequentially to avoid EF Core DbContext concurrency issues
        var totalPatients = await _unitOfWork.Repository<ApplicationUser>()
            .Query()
            .CountAsync(u => u.DoctorProfile == null && u.IsActive);

        var totalDoctors = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .CountAsync(d => d.IsActive);

        var totalAppointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .CountAsync();

        var todayAppointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.TimeSlot)
            .CountAsync(a => a.TimeSlot != null && a.TimeSlot.SlotDateTime.Date == today);

        var totalRevenue = await _unitOfWork.Repository<Payment>()
            .Query()
            .Where(p => p.Status == PaymentStatus.Paid)
            .SumAsync(p => p.Amount);

        var monthlyRevenue = await _unitOfWork.Repository<Payment>()
            .Query()
            .Where(p => p.Status == PaymentStatus.Paid && p.PaidAt >= firstDayOfMonth)
            .SumAsync(p => p.Amount);

        var pendingVerifications = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .CountAsync(d => !d.IsVerified && d.IsActive);

        // Revenue by month for the current year
        var currentYear = today.Year;
        var revenueReport = await GetRevenueByMonthAsync(currentYear);

        // Appointments by specialization
        var bySpecialization = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Doctor)
            .GroupBy(a => a.Doctor.Specialization)
            .Select(g => new SpecializationStatItem
            {
                Specialization = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(s => s.Count)
            .Take(10)
            .ToListAsync();

        return new DashboardSummaryViewModel
        {
            TotalPatients = totalPatients,
            TotalDoctors = totalDoctors,
            TotalAppointments = totalAppointments,
            TodayAppointments = todayAppointments,
            TotalRevenue = totalRevenue,
            MonthlyRevenue = monthlyRevenue,
            PendingVerifications = pendingVerifications,
            RevenueByMonth = revenueReport.MonthlyRevenue,
            AppointmentsBySpecialization = bySpecialization
        };
    }

    /// <inheritdoc />
    public async Task<byte[]> ExportReportPdfAsync(DateTime from, DateTime to)
    {
        // Gather the data for the PDF
        var stats = await GetAppointmentStatsAsync(from, to);
        var performance = (await GetDoctorPerformanceAsync(from, to)).ToList();

        // Build a simple text-based report as UTF-8 bytes.
        // For a real implementation, inject IPdfService and use QuestPDF / iTextSharp.
        var lines = new List<string>
        {
            $"BÁO CÁO TỔNG HỢP",
            $"Kỳ báo cáo: {from:dd/MM/yyyy} – {to:dd/MM/yyyy}",
            $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
            string.Empty,
            "── THỐNG KÊ LỊCH HẸN ──",
            $"Tổng cuộc hẹn       : {stats.TotalAppointments}",
            $"Hoàn thành          : {stats.CompletedAppointments} ({stats.CompletionRate:F1}%)",
            $"Đã hủy              : {stats.CancelledAppointments} ({stats.CancellationRate:F1}%)",
            $"Không đến           : {stats.NoShowAppointments} ({stats.NoShowRate:F1}%)",
            string.Empty,
            "── HIỆU SUẤT BÁC SĨ ──"
        };

        foreach (var doc in performance)
        {
            lines.Add($"  {doc.DoctorName} ({doc.Specialization}): " +
                      $"{doc.TotalAppointments} hẹn, {doc.CompletedAppointments} hoàn thành, " +
                      $"Doanh thu: {doc.Revenue:N0} VNĐ, Điểm TB: {doc.AverageRating:F1}");
        }

        var content = string.Join(Environment.NewLine, lines);

        _logger.LogInformation("Xuất báo cáo PDF từ {From} đến {To}.", from, to);

        return System.Text.Encoding.UTF8.GetBytes(content);
    }
}
