using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalBooking.Web.Controllers;

// [Authorize(Roles = "Admin")]
public class SystemSettingController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public SystemSettingController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var settings = await _unitOfWork.Repository<SystemSetting>().GetAllAsync();
        var model = settings.Select(s => new SystemSettingViewModel
        {
            Id = s.Id,
            Key = s.Key,
            Value = s.Value,
            Description = s.Description
        });
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SystemSettingViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemSettingViewModel model)
    {
        if (ModelState.IsValid)
        {
            var setting = new SystemSetting
            {
                Key = model.Key,
                Value = model.Value,
                Description = model.Description
            };
            await _unitOfWork.Repository<SystemSetting>().AddAsync(setting);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Thêm cấu hình thành công!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var setting = await _unitOfWork.Repository<SystemSetting>().GetByIdAsync(id);
        if (setting == null) return NotFound();

        var model = new SystemSettingViewModel
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.Value,
            Description = setting.Description
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SystemSettingViewModel model)
    {
        if (ModelState.IsValid)
        {
            var setting = await _unitOfWork.Repository<SystemSetting>().GetByIdAsync(model.Id);
            if (setting == null) return NotFound();

            setting.Key = model.Key;
            setting.Value = model.Value;
            setting.Description = model.Description;

            await _unitOfWork.Repository<SystemSetting>().UpdateAsync(setting);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Cập nhật cấu hình thành công!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var setting = await _unitOfWork.Repository<SystemSetting>().GetByIdAsync(id);
        if (setting != null)
        {
            await _unitOfWork.Repository<SystemSetting>().DeleteAsync(setting);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Xóa cấu hình thành công!";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateValue([FromBody] UpdateSettingValueRequest request)
    {
        var setting = await _unitOfWork.Repository<SystemSetting>().GetByIdAsync(request.Id);
        if (setting == null) return NotFound();

        setting.Value = request.Value;
        await _unitOfWork.Repository<SystemSetting>().UpdateAsync(setting);
        await _unitOfWork.SaveChangesAsync();
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Không có file được tải lên.");
        }

        try
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var fileUrl = "/uploads/" + uniqueFileName;
            return Ok(new { url = fileUrl });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Lỗi server: {ex.Message}");
        }
    }
}

public class UpdateSettingValueRequest
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
}
