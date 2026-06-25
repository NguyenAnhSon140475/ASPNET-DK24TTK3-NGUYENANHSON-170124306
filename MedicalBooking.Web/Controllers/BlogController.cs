using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Hiển thị bài viết công khai: Blog, Tin tức, Đội ngũ bác sĩ.
/// Không yêu cầu đăng nhập.
/// </summary>
public class BlogController : Controller
{
    private readonly IArticleService _articleService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Khởi tạo controller với dependency IArticleService và IUnitOfWork.
    /// </summary>
    public BlogController(IArticleService articleService, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _articleService = articleService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    // ─────────────────────────────────────────────────────────────
    //  Danh sách bài viết
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị danh sách bài viết đã xuất bản.
    /// Cho phép lọc theo danh mục (Blog, News).
    /// </summary>
    /// <param name="category">Danh mục cần lọc (tùy chọn).</param>
    /// <param name="page">Số trang hiện tại.</param>
    [HttpGet]
    public async Task<IActionResult> Index(string? category = null, int page = 1)
    {
        const int pageSize = 9;

        var publishedArticles = await _articleService.GetPublishedArticlesAsync();

        // Lọc theo danh mục Blog hoặc News (không lấy DoctorTeam ở đây)
        var filtered = publishedArticles
            .Where(a => a.Category != "DoctorTeam");

        if (!string.IsNullOrWhiteSpace(category))
        {
            filtered = filtered.Where(a => a.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = filtered.Count();
        var pagedItems = filtered
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ArticleListViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Summary = a.Summary,
                Slug = a.Slug,
                Category = a.Category,
                ImageUrl = a.ImageUrl,
                IsPublished = a.IsPublished,
                CreatedAt = a.CreatedAt,
                Author = a.Author
            })
            .ToList();

        ViewBag.CurrentCategory = category;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        ViewBag.TotalCount = totalCount;

        return View(pagedItems);
    }

    // ─────────────────────────────────────────────────────────────
    //  Chi tiết bài viết
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị chi tiết một bài viết theo slug.
    /// Tăng lượt xem mỗi khi trang được truy cập.
    /// </summary>
    /// <param name="slug">Slug (đường dẫn thân thiện) của bài viết.</param>
    [HttpGet("Blog/Details/{slug}")]
    [HttpGet("Blog/Details")]
    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var article = await _articleService.GetBySlugAsync(slug);
        if (article == null || !article.IsPublished)
        {
            return NotFound();
        }

        // Tăng lượt xem
        article.ViewCount++;
        await _articleService.UpdateAsync(article);

        var viewModel = new ArticleDetailViewModel
        {
            Id = article.Id,
            Title = article.Title,
            Summary = article.Summary,
            Content = article.Content,
            Category = article.Category,
            ImageUrl = article.ImageUrl,
            CreatedAt = article.CreatedAt,
            Author = article.Author,
            Tags = article.Tags,
            ViewCount = article.ViewCount
        };

        return View(viewModel);
    }

    // ─────────────────────────────────────────────────────────────
    //  Đội ngũ bác sĩ
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Hiển thị toàn bộ bác sĩ đã được duyệt từ DoctorProfile (không phải Articles).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DoctorTeam(string? spec = null)
    {
        var allDoctors = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Where(d => d.IsVerified && d.IsActive)
            .OrderByDescending(d => d.AverageRating)
            .ThenByDescending(d => d.YearsOfExperience)
            .ToListAsync();

        // Danh sách chuyên khoa distinct để làm filter tab
        var specialties = allDoctors
            .Select(d => d.Specialization)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        // Lọc nếu có filter theo chuyên khoa
        var filtered = string.IsNullOrEmpty(spec)
            ? allDoctors
            : allDoctors.Where(d => d.Specialization.Equals(spec, StringComparison.OrdinalIgnoreCase)).ToList();

        var doctorVMs = filtered.Select(d => new DoctorPublicViewModel
        {
            Id = d.Id,
            FullName = d.User?.FullName ?? "Bác sĩ",
            Specialization = d.Specialization,
            Biography = d.Biography,
            AvatarUrl = d.AvatarUrl,
            YearsOfExperience = d.YearsOfExperience,
            ConsultationFee = d.ConsultationFee,
            AverageRating = d.AverageRating,
            TotalReviews = d.TotalReviews,
            Education = d.Education,
            ClinicName = d.DoctorClinics.FirstOrDefault(dc => dc.IsActive)?.Clinic?.Name
        }).ToList();

        ViewBag.Specialties = specialties;
        ViewBag.CurrentSpec = spec;
        return View(doctorVMs);
    }

    // ─────────────────────────────────────────────────────────────
    //  Chuyên khoa
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> Specialty()
    {
        // Lấy toàn bộ bác sĩ đã duyệt, group theo chuyên khoa
        var allDoctors = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Where(d => d.IsVerified && d.IsActive)
            .ToListAsync();

        var specialtyGroups = allDoctors
            .GroupBy(d => d.Specialization)
            .OrderBy(g => g.Key)
            .Select(g => new SpecialtyViewModel
            {
                Name = g.Key,
                DoctorCount = g.Count(),
                // Ảnh đại diện: lấy ảnh bác sĩ đầu tiên có avatar, nếu không thì null
                ImageUrl = g.FirstOrDefault(d => !string.IsNullOrEmpty(d.AvatarUrl))?.AvatarUrl,
                Doctors = g.Take(3).Select(d => new DoctorPublicViewModel
                {
                    Id = d.Id,
                    FullName = d.User?.FullName ?? "Bác sĩ",
                    AvatarUrl = d.AvatarUrl,
                    YearsOfExperience = d.YearsOfExperience
                }).ToList()
            })
            .ToList();

        return View(specialtyGroups);
    }

    // ─────────────────────────────────────────────────────────────
    //  Giới thiệu
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> AboutUs()
    {
        var publishedArticles = await _articleService.GetPublishedArticlesAsync();
        var aboutArticle = publishedArticles
            .Where(a => a.Category.Equals("AboutUs", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefault();

        if (aboutArticle == null)
        {
            return NotFound("Chưa có bài viết giới thiệu nào.");
        }

        // Just redirect to the details page of the About Us article
        return RedirectToAction("Details", new { slug = aboutArticle.Slug });
    }
}
