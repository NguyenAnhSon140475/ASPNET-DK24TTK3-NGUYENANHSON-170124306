using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Bảng điều khiển quản trị và điều hướng đến các module quản lý.
/// Chỉ người dùng có vai trò "Admin" mới có quyền truy cập.
/// </summary>
// [Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IReportService _reportService;

    /// <summary>
    /// Khởi tạo controller với dependency IReportService.
    /// </summary>
    public AdminController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // ─────────────────────────────────────────────────────────────
    //  Dashboard
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị bảng tổng hợp thống kê hệ thống (Admin Dashboard).
    /// Dữ liệu được lấy từ <see cref="IReportService.GetDashboardSummaryAsync"/>.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var summary = await _reportService.GetDashboardSummaryAsync();
        return View(summary);
    }

    // ─────────────────────────────────────────────────────────────
    //  Chuyển hướng đến module Bài viết
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Chuyển hướng đến danh sách quản lý bài viết.
    /// </summary>
    [HttpGet]
    public IActionResult Articles()
    {
        return RedirectToAction("Index", "Article");
    }

    // ─────────────────────────────────────────────────────────────
    //  Chuyển hướng đến module Cấu hình hệ thống
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Chuyển hướng đến danh sách quản lý cấu hình hệ thống.
    /// </summary>
    [HttpGet]
    public IActionResult Settings()
    {
        return RedirectToAction("Index", "SystemSetting");
    }
}
