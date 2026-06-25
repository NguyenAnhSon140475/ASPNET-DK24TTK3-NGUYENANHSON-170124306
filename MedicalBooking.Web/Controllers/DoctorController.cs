using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Cung cấp bảng điều khiển và quản lý lịch hẹn cho bác sĩ.
/// Chỉ người dùng có vai trò "Doctor" mới có quyền truy cập.
/// </summary>
[Authorize(Roles = "Doctor")]
public class DoctorController : Controller
{
    private readonly IDoctorService _doctorService;
    private readonly IAppointmentService _appointmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với các dependency được inject.
    /// </summary>
    public DoctorController(
        IDoctorService doctorService,
        IAppointmentService appointmentService,
        UserManager<ApplicationUser> userManager)
    {
        _doctorService = doctorService;
        _appointmentService = appointmentService;
        _userManager = userManager;
    }

    // ─────────────────────────────────────────────────────────────
    //  Dashboard
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị bảng điều khiển bác sĩ với số lịch hẹn hôm nay
    /// và tổng số bệnh nhân trong tháng.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Lấy hồ sơ bác sĩ theo userId
        var doctorProfile = await _doctorService.GetDoctorProfileByUserIdAsync(currentUser.Id);
        if (doctorProfile == null)
        {
            TempData["Warning"] = "Hồ sơ bác sĩ chưa được thiết lập. Vui lòng liên hệ quản trị viên.";
            return View(new DoctorDashboardViewModel());
        }

        // Lịch hẹn hôm nay của bác sĩ
        var allAppointments = await _appointmentService.GetByDoctorAsync(doctorProfile.Id);

        var today = DateTime.UtcNow.Date;
        var todayCount = allAppointments
            .Count(a => a.AppointmentDate.Date == today);

        // Tổng số bệnh nhân trong tháng hiện tại (đếm distinct bệnh nhân)
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var monthlyPatients = allAppointments
            .Where(a => a.AppointmentDate >= startOfMonth
                     && a.Status == AppointmentStatus.Completed)
            .Select(a => a.PatientName)
            .Distinct()
            .Count();

        // Lịch khám hôm nay
        var todaySchedule = allAppointments
            .Where(a => a.AppointmentDate.Date == today)
            .OrderBy(a => a.AppointmentTime)
            .ToList();

        var viewModel = new DoctorDashboardViewModel
        {
            TodayAppointments = todayCount,
            TotalPatients = monthlyPatients,
            AverageRating = doctorProfile.AverageRating,
            TodaySchedule = todaySchedule
        };

        ViewBag.DoctorName = currentUser.FullName ?? currentUser.UserName;
        return View(viewModel);
    }

    // ─────────────────────────────────────────────────────────────
    //  Danh sách lịch hẹn hôm nay
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị danh sách lịch hẹn hôm nay của bác sĩ.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Appointments()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var doctorProfile = await _doctorService.GetDoctorProfileByUserIdAsync(currentUser.Id);
        if (doctorProfile == null)
        {
            return View(Enumerable.Empty<AppointmentListViewModel>());
        }

        var allAppointments = await _appointmentService.GetByDoctorAsync(doctorProfile.Id);
        var today = DateTime.UtcNow.Date;

        var todayAppointments = allAppointments
            .Where(a => a.AppointmentDate.Date == today)
            .OrderBy(a => a.AppointmentTime)
            .ToList();

        return View(todayAppointments);
    }

    // ─────────────────────────────────────────────────────────────
    //  Xác nhận lịch hẹn
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Xác nhận lịch hẹn (chuyển trạng thái sang Confirmed).
    /// </summary>
    /// <param name="id">Mã lịch hẹn.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmAppointment(int id)
    {
        var success = await _appointmentService.UpdateStatusAsync(id, AppointmentStatus.Confirmed);
        if (success)
        {
            TempData["Success"] = "Đã xác nhận lịch hẹn thành công.";
        }
        else
        {
            TempData["Error"] = "Không thể xác nhận lịch hẹn. Vui lòng thử lại.";
        }

        return RedirectToAction(nameof(Appointments));
    }

    // ─────────────────────────────────────────────────────────────
    //  Hoàn thành lịch hẹn
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Đánh dấu lịch hẹn đã hoàn thành (chuyển trạng thái sang Completed).
    /// </summary>
    /// <param name="id">Mã lịch hẹn.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteAppointment(int id)
    {
        var success = await _appointmentService.UpdateStatusAsync(id, AppointmentStatus.Completed);
        if (success)
        {
            TempData["Success"] = "Lịch hẹn đã được đánh dấu hoàn thành.";
        }
        else
        {
            TempData["Error"] = "Không thể cập nhật trạng thái lịch hẹn. Vui lòng thử lại.";
        }

        return RedirectToAction(nameof(Appointments));
    }

    // ─────────────────────────────────────────────────────────────
    //  Quản lý lịch làm việc
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Schedule()
    {
        return View();
    }

    // ─────────────────────────────────────────────────────────────
    //  Khám bệnh & Lập bệnh án
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Examine(int id)
    {
        ViewBag.AppointmentId = id;
        return View();
    }
}
