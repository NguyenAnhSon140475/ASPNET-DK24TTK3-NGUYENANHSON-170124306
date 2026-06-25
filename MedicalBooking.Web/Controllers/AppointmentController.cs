using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Điều khiển các chức năng tìm kiếm bác sĩ, đặt lịch hẹn,
/// xem danh sách lịch hẹn và hủy lịch của bệnh nhân.
/// </summary>
[Authorize]
public class AppointmentController : Controller
{
    private readonly IDoctorService _doctorService;
    private readonly ISlotService _slotService;
    private readonly IAppointmentService _appointmentService;
    private readonly IClinicService _clinicService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với các dependency được inject.
    /// </summary>
    public AppointmentController(
        IDoctorService doctorService,
        ISlotService slotService,
        IAppointmentService appointmentService,
        IClinicService clinicService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
    {
        _doctorService = doctorService;
        _slotService = slotService;
        _appointmentService = appointmentService;
        _clinicService = clinicService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    // ─────────────────────────────────────────────────────────────
    //  Tìm kiếm bác sĩ
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị trang tìm kiếm bác sĩ và kết quả tìm kiếm.
    /// Không yêu cầu đăng nhập.
    /// </summary>
    /// <param name="model">Các tiêu chí tìm kiếm.</param>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] DoctorSearchViewModel model)
    {
        // Lấy danh sách chuyên khoa để hiển thị dropdown
        var specializations = await _doctorService.GetSpecializationsAsync();
        ViewBag.Specializations = specializations;

        // Tìm kiếm bác sĩ theo tiêu chí
        var doctors = await _doctorService.SearchDoctorsAsync(
            keyword: null,
            specialization: model.Specialization,
            city: model.City,
            maxFee: model.MaxFee,
            page: model.Page,
            pageSize: 12);

        ViewBag.SearchModel = model;
        return View(doctors);
    }

    // ─────────────────────────────────────────────────────────────
    //  Đặt lịch hẹn
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị form đặt lịch hẹn với thông tin khung giờ hoặc bác sĩ đã chọn.
    /// </summary>
    /// <param name="slotId">Mã khung giờ khám (tùy chọn).</param>
    /// <param name="doctorId">Mã bác sĩ (tùy chọn).</param>
    [HttpGet]
    public async Task<IActionResult> Book(int? slotId, int? doctorId)
    {
        if (slotId == null && doctorId == null)
        {
            TempData["Error"] = "Vui lòng chọn bác sĩ hoặc khung giờ khám.";
            return RedirectToAction(nameof(Search));
        }

        var clinics = await _clinicService.GetAllClinicsAsync();
        BookAppointmentViewModel viewModel;

        if (slotId.HasValue && slotId.Value > 0)
        {
            var slot = await _unitOfWork.Repository<TimeSlot>().GetByIdAsync(slotId.Value);
            if (slot == null || !slot.IsAvailable)
            {
                TempData["Error"] = "Khung giờ này không còn khả dụng. Vui lòng chọn khung giờ khác.";
                return RedirectToAction(nameof(Search));
            }

            var schedule = await _unitOfWork.Repository<DoctorSchedule>().GetByIdAsync(slot.DoctorScheduleId);
            var doctorProfile = await _doctorService.GetDoctorProfileAsync(schedule?.DoctorProfileId ?? 0);

            viewModel = new BookAppointmentViewModel
            {
                SlotId = slot.Id,
                DoctorProfileId = schedule?.DoctorProfileId ?? 0,
                ClinicId = clinics.FirstOrDefault()?.Id ?? 0,
                SlotDateTime = slot.SlotDateTime,
                DoctorName = doctorProfile?.FullName ?? string.Empty,
                Specialization = doctorProfile?.Specialization ?? string.Empty,
                ConsultationFee = doctorProfile?.ConsultationFee ?? 0,
                ClinicName = clinics.FirstOrDefault()?.Name ?? string.Empty
            };
        }
        else
        {
            var doctorProfile = await _doctorService.GetDoctorProfileAsync(doctorId!.Value);
            if (doctorProfile == null)
            {
                TempData["Error"] = "Bác sĩ không tồn tại.";
                return RedirectToAction(nameof(Search));
            }

            viewModel = new BookAppointmentViewModel
            {
                DoctorProfileId = doctorProfile.Id,
                ClinicId = clinics.FirstOrDefault()?.Id ?? 0,
                DoctorName = doctorProfile.FullName,
                Specialization = doctorProfile.Specialization,
                ConsultationFee = doctorProfile.ConsultationFee,
                ClinicName = clinics.FirstOrDefault()?.Name ?? string.Empty
            };
        }

        // Lấy danh sách khung giờ khám còn trống trong 7 ngày tới
        var today = DateTime.UtcNow.Date;
        var allSlots = new List<TimeSlotViewModel>();
        for (int i = 0; i < 7; i++)
        {
            var date = today.AddDays(i);
            var daySlots = await _slotService.GetTimeSlotsAsync(viewModel.DoctorProfileId, date);
            allSlots.AddRange(daySlots);
        }

        ViewBag.Clinics = clinics;
        ViewBag.AvailableSlots = allSlots;
        return View(viewModel);
    }

    /// <summary>
    /// Xử lý form đặt lịch hẹn và tạo lịch hẹn mới.
    /// </summary>
    /// <param name="model">Dữ liệu form đặt lịch.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var clinics = await _clinicService.GetAllClinicsAsync();
            ViewBag.Clinics = clinics;

            var today = DateTime.UtcNow.Date;
            var allSlots = new List<TimeSlotViewModel>();
            for (int i = 0; i < 7; i++)
            {
                var date = today.AddDays(i);
                var daySlots = await _slotService.GetTimeSlotsAsync(model.DoctorProfileId, date);
                allSlots.AddRange(daySlots);
            }
            ViewBag.AvailableSlots = allSlots;
            return View(model);
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var dto = new CreateAppointmentDto
        {
            PatientId = currentUser.Id,
            DoctorProfileId = model.DoctorProfileId,
            TimeSlotId = model.SlotId,
            ClinicId = model.ClinicId,
            Symptoms = model.Symptoms,
            InsuranceNumber = model.InsuranceNumber,
            DiscountCode = model.DiscountCode
        };

        try
        {
            await _appointmentService.CreateAppointmentAsync(dto);
            TempData["Success"] = "Đặt lịch hẹn thành công! Chúng tôi sẽ xác nhận lịch hẹn của bạn sớm.";
            return RedirectToAction("MyAppointments", "Patient");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi đặt lịch hẹn. Vui lòng thử lại.");
        }

        var clinicsRetry = await _clinicService.GetAllClinicsAsync();
        ViewBag.Clinics = clinicsRetry;

        var todayRetry = DateTime.UtcNow.Date;
        var allSlotsRetry = new List<TimeSlotViewModel>();
        for (int i = 0; i < 7; i++)
        {
            var date = todayRetry.AddDays(i);
            var daySlots = await _slotService.GetTimeSlotsAsync(model.DoctorProfileId, date);
            allSlotsRetry.AddRange(daySlots);
        }
        ViewBag.AvailableSlots = allSlotsRetry;
        return View(model);
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        return View();
    }

    // ─────────────────────────────────────────────────────────────
    //  Chi tiết lịch hẹn
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Xem chi tiết một lịch hẹn cụ thể.
    /// </summary>
    /// <param name="id">Mã lịch hẹn.</param>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    // ─────────────────────────────────────────────────────────────
    //  Hủy lịch hẹn
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hủy lịch hẹn theo ID (chỉ bệnh nhân sở hữu mới có thể hủy).
    /// </summary>
    /// <param name="id">Mã lịch hẹn cần hủy.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var success = await _appointmentService.CancelAppointmentAsync(id, currentUser.Id);
        if (success)
        {
            TempData["Success"] = "Lịch hẹn đã được hủy thành công.";
        }
        else
        {
            TempData["Error"] = "Không thể hủy lịch hẹn. Lịch hẹn có thể không tồn tại hoặc không thuộc về bạn.";
        }

        return RedirectToAction("MyAppointments", "Patient");
    }
}
