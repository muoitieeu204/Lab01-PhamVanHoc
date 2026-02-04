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

        public override async Task<NewsArticle?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .FirstOrDefaultAsync(n => n.NewsArticleID == id);
        }

        public async Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate)
        {
            return await _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Where(a => a.CreatedDate >= starDate && a.CreatedDate <= endDate)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status)
        {
            return await _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Where(a => a.NewsStatus == status)
                .ToListAsync();
        }

        public async Task<NewsArticle?> GetAllByStaffIdAsync(int staffID)
        {
            var articles = await _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Where(a => a.CreatedById == staffID)
                .FirstOrDefaultAsync();
            if (articles == null) return null;
            return articles;
        }

        public async Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive)
        {
            var query = _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(a => a.NewsTitle.Contains(title));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(a => a.CategoryID == categoryId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.NewsStatus == isActive.Value);
            }

            var articles = await query.ToListAsync();
            return articles;
        }

        public async Task<(IEnumerable<NewsArticle> Items, int TotalCount)> SearchNewsArticlePagedAsync(
            string? title,
            int? categoryId,
            bool? isActive,
            int page,
            int pageSize,
            string? sortBy = null,
            bool isDescending = false)
        {
            var query = _dbSet
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(a => a.NewsTitle.Contains(title));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(a => a.CategoryID == categoryId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.NewsStatus == isActive.Value);
            }

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortBy?.ToLower() switch
            {
                "title" => isDescending ? query.OrderByDescending(n => n.NewsTitle) : query.OrderBy(n => n.NewsTitle),
                "date" => isDescending ? query.OrderByDescending(n => n.CreatedDate) : query.OrderBy(n => n.CreatedDate),
                "category" => isDescending ? query.OrderByDescending(n => n.Category.CategoryName) : query.OrderBy(n => n.Category.CategoryName),
                _ => query.OrderByDescending(n => n.CreatedDate)
            };

            // Apply pagination
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
