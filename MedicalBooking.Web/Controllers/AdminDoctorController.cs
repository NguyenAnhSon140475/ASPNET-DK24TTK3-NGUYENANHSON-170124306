using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Module quản lý bác sĩ dành cho Admin:
/// - Xem danh sách toàn bộ bác sĩ
/// - Tạo tài khoản bác sĩ + hồ sơ
/// - Duyệt / Từ chối hồ sơ
/// - Chỉnh sửa hồ sơ bác sĩ
/// </summary>
// [Authorize(Roles = "Admin")]
public class AdminDoctorController : Controller
{
    private readonly IDoctorService _doctorService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminDoctorController(
        IDoctorService doctorService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
    {
        _doctorService = doctorService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    // ─────────────────────────────────────────────────────────────
    //  Danh sách bác sĩ
    // ─────────────────────────────────────────────────────────────

    /// <summary>Danh sách tất cả bác sĩ trong hệ thống.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? filter = null)
    {
        // Lấy tất cả DoctorProfile + user thông qua repository
        var allProfiles = await _unitOfWork.Repository<DoctorProfile>().GetAllAsync();

        // Lọc theo trạng thái
        var filtered = filter switch
        {
            "verified"   => allProfiles.Where(d => d.IsVerified && d.IsActive),
            "pending"    => allProfiles.Where(d => !d.IsVerified && d.IsActive),
            "inactive"   => allProfiles.Where(d => !d.IsActive),
            _            => allProfiles
        };

        // Gắn thêm thông tin user
        var result = new List<AdminDoctorListItem>();
        foreach (var p in filtered.OrderByDescending(d => d.CreatedAt))
        {
            var user = await _userManager.FindByIdAsync(p.UserId);
            result.Add(new AdminDoctorListItem
            {
                Id              = p.Id,
                FullName        = user?.FullName ?? "—",
                Email           = user?.Email ?? "—",
                PhoneNumber     = user?.PhoneNumber ?? "—",
                Specialization  = p.Specialization,
                LicenseNumber   = p.LicenseNumber,
                YearsOfExperience = p.YearsOfExperience,
                ConsultationFee = p.ConsultationFee,
                IsVerified      = p.IsVerified,
                IsActive        = p.IsActive,
                AverageRating   = p.AverageRating,
                TotalReviews    = p.TotalReviews,
                TreatedDiseases = p.TreatedDiseases,
                CreatedAt       = p.CreatedAt
            });
        }

        ViewBag.Filter       = filter ?? "all";
        ViewBag.TotalCount   = allProfiles.Count();
        ViewBag.VerifiedCount = allProfiles.Count(d => d.IsVerified);
        ViewBag.PendingCount  = allProfiles.Count(d => !d.IsVerified && d.IsActive);
        return View(result);
    }

    // ─────────────────────────────────────────────────────────────
    //  Tạo bác sĩ mới
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateDoctorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDoctorViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // 1. Kiểm tra email đã tồn tại chưa
        var existing = await _userManager.FindByEmailAsync(model.Email);
        if (existing != null)
        {
            ModelState.AddModelError("Email", "Email này đã được sử dụng.");
            return View(model);
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // 2. Tạo tài khoản Identity
            var user = new ApplicationUser
            {
                UserName    = model.Email,
                Email       = model.Email,
                FullName    = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Address     = model.Address,
                IsActive    = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var e in createResult.Errors)
                    ModelState.AddModelError(string.Empty, e.Description);
                await _unitOfWork.RollbackTransactionAsync();
                return View(model);
            }

            // 3. Gán role Doctor
            await _userManager.AddToRoleAsync(user, "Doctor");

            // 4. Tạo DoctorProfile
            var profile = new DoctorProfile
            {
                UserId              = user.Id,
                Specialization      = model.Specialization,
                LicenseNumber       = model.LicenseNumber,
                YearsOfExperience   = model.YearsOfExperience,
                Biography           = model.Biography,
                Education           = model.Education,
                ConsultationFee     = model.ConsultationFee,
                TreatedDiseases     = model.TreatedDiseases,
                IsVerified          = model.IsVerified,   // Admin có thể duyệt ngay
                IsActive            = true,
                CreatedAt           = DateTime.UtcNow
            };

            await _unitOfWork.Repository<DoctorProfile>().AddAsync(profile);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            TempData["Success"] = $"Đã tạo tài khoản bác sĩ {model.FullName} thành công!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            ModelState.AddModelError(string.Empty, "Lỗi hệ thống: " + ex.Message);
            return View(model);
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Chỉnh sửa hồ sơ bác sĩ
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var profile = await _unitOfWork.Repository<DoctorProfile>().GetByIdAsync(id);
        if (profile == null) return NotFound();

        var user = await _userManager.FindByIdAsync(profile.UserId);

        var model = new EditDoctorViewModel
        {
            Id                  = profile.Id,
            FullName            = user?.FullName ?? "",
            PhoneNumber         = user?.PhoneNumber ?? "",
            Address             = user?.Address ?? "",
            Specialization      = profile.Specialization,
            LicenseNumber       = profile.LicenseNumber,
            YearsOfExperience   = profile.YearsOfExperience,
            Biography           = profile.Biography,
            Education           = profile.Education,
            ConsultationFee     = profile.ConsultationFee,
            TreatedDiseases     = profile.TreatedDiseases,
            AvatarUrl           = profile.AvatarUrl,
            IsVerified          = profile.IsVerified,
            IsActive            = profile.IsActive
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditDoctorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var profile = await _unitOfWork.Repository<DoctorProfile>().GetByIdAsync(id);
        if (profile == null) return NotFound();

        var user = await _userManager.FindByIdAsync(profile.UserId);
        if (user != null)
        {
            user.FullName    = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address     = model.Address;
            await _userManager.UpdateAsync(user);
        }

        profile.Specialization    = model.Specialization;
        profile.LicenseNumber     = model.LicenseNumber;
        profile.YearsOfExperience = model.YearsOfExperience;
        profile.Biography         = model.Biography;
        profile.Education         = model.Education;
        profile.ConsultationFee   = model.ConsultationFee;
        profile.TreatedDiseases   = model.TreatedDiseases;
        profile.AvatarUrl         = model.AvatarUrl;
        profile.IsVerified        = model.IsVerified;
        profile.IsActive          = model.IsActive;
        profile.UpdatedAt         = DateTime.UtcNow;

        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(profile);
        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật hồ sơ bác sĩ thành công.";
        return RedirectToAction(nameof(Index));
    }

    // ─────────────────────────────────────────────────────────────
    //  Duyệt hồ sơ bác sĩ
    // ─────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(int id)
    {
        var success = await _doctorService.VerifyDoctorAsync(id);
        TempData[success ? "Success" : "Error"] =
            success ? "Đã duyệt hồ sơ bác sĩ thành công." : "Không thể duyệt hồ sơ này.";
        return RedirectToAction(nameof(Index), new { filter = "pending" });
    }

    // ─────────────────────────────────────────────────────────────
    //  Từ chối hồ sơ bác sĩ
    // ─────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var success = await _doctorService.RejectDoctorAsync(id);
        TempData[success ? "Success" : "Error"] =
            success ? "Đã từ chối hồ sơ bác sĩ." : "Không thể từ chối hồ sơ này.";
        return RedirectToAction(nameof(Index), new { filter = "pending" });
    }

    // ─────────────────────────────────────────────────────────────
    //  Toggle Active / Inactive
    // ─────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var profile = await _unitOfWork.Repository<DoctorProfile>().GetByIdAsync(id);
        if (profile == null) return NotFound();

        profile.IsActive  = !profile.IsActive;
        profile.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(profile);
        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = profile.IsActive ? "Đã kích hoạt tài khoản bác sĩ." : "Đã vô hiệu hóa tài khoản bác sĩ.";
        return RedirectToAction(nameof(Index));
    }
}

// ─────────────────────────────────────────────────────────────
//  Local ViewModels (chỉ dùng trong module này)
// ─────────────────────────────────────────────────────────────


/// <summary>Item trong danh sách bác sĩ của Admin.</summary>
public class AdminDoctorListItem
{
    public int Id { get; set; }
    public string FullName        { get; set; } = "";
    public string Email           { get; set; } = "";
    public string PhoneNumber     { get; set; } = "";
    public string Specialization  { get; set; } = "";
    public string LicenseNumber   { get; set; } = "";
    public int    YearsOfExperience { get; set; }
    public decimal ConsultationFee { get; set; }
    public bool   IsVerified      { get; set; }
    public bool   IsActive        { get; set; }
    public double AverageRating   { get; set; }
    public int    TotalReviews    { get; set; }
    public string? TreatedDiseases { get; set; }
    public DateTime CreatedAt     { get; set; }
}

/// <summary>Form tạo bác sĩ mới từ Admin.</summary>
public class CreateDoctorViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = "Doctor@123";

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập chuyên khoa.")]
    [Display(Name = "Chuyên khoa")]
    public string Specialization { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số giấy phép hành nghề.")]
    [Display(Name = "Số GPHN")]
    public string LicenseNumber { get; set; } = "";

    [Range(0, 80)]
    [Display(Name = "Số năm kinh nghiệm")]
    public int YearsOfExperience { get; set; }

    [Display(Name = "Tiểu sử / Giới thiệu")]
    public string? Biography { get; set; }

    [Display(Name = "Học vấn")]
    public string? Education { get; set; }

    [Range(0, 50_000_000)]
    [Display(Name = "Phí khám (VNĐ)")]
    public decimal ConsultationFee { get; set; } = 200_000;

    [Display(Name = "Bệnh lý / Triệu chứng điều trị")]
    [MaxLength(2000, ErrorMessage = "Tối đa 2000 ký tự.")]
    public string? TreatedDiseases { get; set; }

    [Display(Name = "Duyệt ngay")]
    public bool IsVerified { get; set; } = true;
}

/// <summary>Form sửa hồ sơ bác sĩ từ Admin.</summary>
public class EditDoctorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Phone]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập chuyên khoa.")]
    [Display(Name = "Chuyên khoa")]
    public string Specialization { get; set; } = "";

    [Required]
    [Display(Name = "Số GPHN")]
    public string LicenseNumber { get; set; } = "";

    [Range(0, 80)]
    [Display(Name = "Số năm KN")]
    public int YearsOfExperience { get; set; }

    [Display(Name = "Tiểu sử")]
    public string? Biography { get; set; }

    [Display(Name = "Học vấn")]
    public string? Education { get; set; }

    [Range(0, 50_000_000)]
    [Display(Name = "Phí khám (VNĐ)")]
    public decimal ConsultationFee { get; set; }

    [Display(Name = "Bệnh lý / Triệu chứng điều trị")]
    [MaxLength(2000, ErrorMessage = "Tối đa 2000 ký tự.")]
    public string? TreatedDiseases { get; set; }

    [Display(Name = "Đã duyệt")]
    public bool IsVerified { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; }

    [MaxLength(500)]
    [Display(Name = "URL ảnh đại diện (Avatar)")]
    public string? AvatarUrl { get; set; }
}
