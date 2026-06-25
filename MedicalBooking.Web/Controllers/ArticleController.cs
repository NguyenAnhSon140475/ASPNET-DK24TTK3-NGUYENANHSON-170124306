using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MedicalBooking.Common.Helpers;

namespace MedicalBooking.Web.Controllers;

// [Authorize(Roles = "Admin")]
public class ArticleController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;

    public ArticleController(IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
    }

    public async Task<IActionResult> Index()
    {
        var articles = await _unitOfWork.Repository<Article>().GetAllAsync();
        var model = articles.OrderByDescending(a => a.CreatedAt).Select(a => new ArticleListViewModel
        {
            Id = a.Id,
            Title = a.Title,
            Category = a.Category,
            IsPublished = a.IsPublished,
            CreatedAt = a.CreatedAt
        });
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ArticleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ArticleFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var article = new Article
            {
                Title = model.Title,
                Summary = model.Summary,
                Content = model.Content,
                Category = model.Category,
                IsPublished = model.IsPublished,
                CreatedAt = DateTime.UtcNow,
                Author = model.Author,
                Tags = model.Tags,
                Slug = StringHelper.GenerateSlug(model.Title)
            };

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                using var stream = model.ImageFile.OpenReadStream();
                article.ImageUrl = await _cloudinaryService.UploadImageAsync(stream, model.ImageFile.FileName, "articles");
            }

            await _unitOfWork.Repository<Article>().AddAsync(article);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Thêm bài viết thành công!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var article = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
        if (article == null) return NotFound();

        var model = new ArticleFormViewModel
        {
            Id = article.Id,
            Title = article.Title,
            Summary = article.Summary,
            Content = article.Content,
            Category = article.Category,
            IsPublished = article.IsPublished,
            ExistingImageUrl = article.ImageUrl,
            Author = article.Author,
            Tags = article.Tags
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ArticleFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var article = await _unitOfWork.Repository<Article>().GetByIdAsync(model.Id);
            if (article == null) return NotFound();

            article.Title = model.Title;
            article.Summary = model.Summary;
            article.Content = model.Content;
            article.Category = model.Category;
            article.IsPublished = model.IsPublished;
            article.Author = model.Author;
            article.Tags = model.Tags;
            article.Slug = StringHelper.GenerateSlug(model.Title);

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                using var stream = model.ImageFile.OpenReadStream();
                article.ImageUrl = await _cloudinaryService.UploadImageAsync(stream, model.ImageFile.FileName, "articles");
            }

            await _unitOfWork.Repository<Article>().UpdateAsync(article);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Cập nhật bài viết thành công!";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
        if (article != null)
        {
            await _unitOfWork.Repository<Article>().DeleteAsync(article);
            await _unitOfWork.SaveChangesAsync();
            TempData["Success"] = "Xóa bài viết thành công!";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> TogglePublish(int id, [FromBody] TogglePublishRequest request)
    {
        var article = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
        if (article == null) return NotFound();

        article.IsPublished = request.IsPublished;
        await _unitOfWork.Repository<Article>().UpdateAsync(article);
        await _unitOfWork.SaveChangesAsync();
        return Ok();
    }
}

public class TogglePublishRequest
{
    public bool IsPublished { get; set; }
}
