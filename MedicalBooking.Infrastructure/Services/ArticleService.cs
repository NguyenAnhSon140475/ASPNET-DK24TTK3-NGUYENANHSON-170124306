using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Services;

public class ArticleService : IArticleService
{
    private readonly IUnitOfWork _unitOfWork;

    public ArticleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _unitOfWork.Repository<Article>()
            .Query()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Article?> GetBySlugAsync(string slug)
    {
        return await _unitOfWork.Repository<Article>()
            .Query()
            .FirstOrDefaultAsync(a => a.Slug == slug);
    }

    public async Task<IEnumerable<Article>> GetAllAsync()
    {
        return await _unitOfWork.Repository<Article>()
            .Query()
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Article>> GetPublishedArticlesAsync()
    {
        return await _unitOfWork.Repository<Article>()
            .Query()
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Article> CreateAsync(Article article)
    {
        var created = await _unitOfWork.Repository<Article>().AddAsync(article);
        await _unitOfWork.SaveChangesAsync();
        return created;
    }

    public async Task UpdateAsync(Article article)
    {
        await _unitOfWork.Repository<Article>().UpdateAsync(article);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var article = await GetByIdAsync(id);
        if (article != null)
        {
            await _unitOfWork.Repository<Article>().DeleteAsync(article);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
