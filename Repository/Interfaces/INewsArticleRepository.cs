using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Repository.Interfaces
{
    public interface INewsArticleRepository : IGenericRepository<NewsArticle>
    {
        Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status);
        Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive);
        Task<NewsArticle?> GetAllByStaffIdAsync(int staffID);
        Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate);
    }
}
