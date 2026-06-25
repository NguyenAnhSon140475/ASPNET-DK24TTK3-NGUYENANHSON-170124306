using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Cung cấp bảng điều khiển và quản lý lịch hẹn cho bệnh nhân.
/// Chỉ người dùng có vai trò "Patient" mới có quyền truy cập.
/// </summary>
[Authorize(Roles = "Patient")]
public class PatientController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với các dependency được inject.
    /// </summary>
    public PatientController(
        IAppointmentService appointmentService,
        UserManager<ApplicationUser> userManager)
    {
        _appointmentService = appointmentService;
        _userManager = userManager;
    }

    // ─────────────────────────────────────────────────────────────
    //  Dashboard
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị bảng điều khiển bệnh nhân với các lịch hẹn sắp tới.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Lấy tất cả lịch hẹn của bệnh nhân
        var allAppointments = await _appointmentService.GetByPatientAsync(currentUser.Id);

        // Lọc lịch hẹn sắp tới (Pending hoặc Confirmed)
        var upcoming = allAppointments
            .Where(a => a.Status == Core.Enums.AppointmentStatus.Pending
                     || a.Status == Core.Enums.AppointmentStatus.Confirmed)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .Take(5)
            .ToList();

        ViewBag.PatientName = currentUser.FullName ?? currentUser.UserName;
        ViewBag.TotalAppointments = allAppointments.Count();
        ViewBag.UpcomingCount = upcoming.Count;

        return View(upcoming);
    }

    // ─────────────────────────────────────────────────────────────
    //  Danh sách lịch hẹn (có phân trang)
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị danh sách tất cả lịch hẹn của bệnh nhân với phân trang.
    /// </summary>
    /// <param name="page">Số trang hiện tại (bắt đầu từ 1).</param>
    [HttpGet]
    public async Task<IActionResult> MyAppointments(string? status, int page = 1)
    {
        const int pageSize = 10;

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var appointments = await _appointmentService.GetByPatientAsync(currentUser.Id);

        // Lọc theo trạng thái
        if (!string.IsNullOrEmpty(status))
        {
            if (Enum.TryParse<Core.Enums.AppointmentStatus>(status, true, out var parsedStatus))
            {
                appointments = appointments.Where(a => a.Status == parsedStatus);
            }
        }

        // Phân trang thủ công
        var totalCount = appointments.Count();
        var pagedItems = appointments
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        ViewBag.TotalCount = totalCount;
        ViewBag.StatusFilter = status;

        return View(pagedItems);
    }
}
