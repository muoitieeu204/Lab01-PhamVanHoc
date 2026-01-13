using Lab01.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Repository.Implementations
{
    public class NewsArticleRepository : GenericRepository<NewsArticle>, INewsArticleRepository
    {
        public NewsArticleRepository(FUNewsManagementSystemDBContext context) : base(context) { }
        public async Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate)
        {
            return await _dbSet
                .Where(a => a.CreatedDate >= starDate)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status)
        {
            return await _dbSet
                .Where(a => a.NewsStatus == status)
                .ToListAsync();
        }

        public async Task<NewsArticle> GetAllByStaffAsync(int staffID)
        {
            var articles = await _dbSet
                .Where(a => a.CreatedById == staffID)
                .FirstOrDefaultAsync();
            if (articles == null) throw new InvalidOperationException($"No article found for staff ID: {staffID} ");
            return articles;
        }

        public async Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive)
        {
            var articles = await _dbSet
                .Where(a => (a.NewsTitle == title || a.CategoryID == categoryId) && a.NewsStatus == isActive)
                .ToListAsync();
            if (articles == null) throw new InvalidOperationException("No article exist");
            return articles;
        }
    }
}
