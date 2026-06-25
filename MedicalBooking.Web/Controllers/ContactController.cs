using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Hiển thị trang Liên hệ với thông tin từ cấu hình hệ thống.
/// Không yêu cầu đăng nhập.
/// </summary>
public class ContactController : Controller
{
    private readonly ISystemSettingService _settingService;

    /// <summary>
    /// Khởi tạo controller với dependency ISystemSettingService.
    /// </summary>
    public ContactController(ISystemSettingService settingService)
    {
        _settingService = settingService;
    }

    // ─────────────────────────────────────────────────────────────
    //  Trang Liên hệ
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị trang Liên hệ với thông tin địa chỉ, điện thoại, email
    /// được lấy từ cấu hình hệ thống (SystemSetting).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Tải tất cả cấu hình và chuyển thành dictionary để view truy cập dễ dàng
        var allSettings = await _settingService.GetAllAsync();
        var settingsDictionary = allSettings.ToDictionary(
            s => s.Key,
            s => s.Value);

        ViewBag.Settings = settingsDictionary;

        return View(new ContactFormViewModel());
    }

    // ─────────────────────────────────────────────────────────────
    //  Gửi tin nhắn liên hệ
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Xử lý form gửi liên hệ và hiển thị thông báo thành công.
    /// (Tính năng gửi email sẽ được tích hợp sau.)
    /// </summary>
    /// <param name="model">Dữ liệu form liên hệ.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Tải lại cấu hình hệ thống để hiển thị lại trang
            var allSettings = await _settingService.GetAllAsync();
            ViewBag.Settings = allSettings.ToDictionary(s => s.Key, s => s.Value);
            return View("Index", model);
        }

        // TODO: Tích hợp gửi email trong giai đoạn tiếp theo
        // Hiện tại chỉ hiển thị thông báo thành công
        TempData["ContactSuccess"] = $"Cảm ơn {model.FullName}! Chúng tôi đã nhận được tin nhắn của bạn và sẽ phản hồi sớm nhất có thể.";

        return RedirectToAction(nameof(Index));
    }
}
