using MedicalBooking.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Interface for Article service operations.
/// </summary>
public interface IArticleService
{
    Task<Article?> GetByIdAsync(int id);
    Task<Article?> GetBySlugAsync(string slug);
    Task<IEnumerable<Article>> GetAllAsync();
    Task<IEnumerable<Article>> GetPublishedArticlesAsync();
    Task<Article> CreateAsync(Article article);
    Task UpdateAsync(Article article);
    Task DeleteAsync(int id);
}
