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
        public Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate);
        public Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status);
        public Task<NewsArticle> GetAllByStaffAsync(int staffID);
        public Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive);

    }
}
