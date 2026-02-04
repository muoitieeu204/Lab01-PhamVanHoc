using Microsoft.EntityFrameworkCore;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Service.IServices
{
    public interface INewsArticleService
    {
        Task<NewsArticle?> GetByIdAsync(int id);
        Task AddAsync(NewsArticle entity);
        Task UpdateAsync(NewsArticle entity);
        Task DeleteAsync(NewsArticle entity);
        Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate);
        Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status);
        Task<NewsArticle> GetAllByStaffAsync(int staffID);
        Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive);
        Task<(IEnumerable<NewsArticle> Items, int TotalCount)> SearchNewsArticlePagedAsync(
          string? title,
         int? categoryId,
            bool? isActive,
       int page,
            int pageSize,
          string? sortBy = null,
            bool isDescending = false);
    }
}
