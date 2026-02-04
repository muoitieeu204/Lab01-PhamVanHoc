using Lab01.Repository.Interfaces;
using Lab01.Service.IServices;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Service.Services
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly IUnitOfWork _unitOfWork;
        public NewsArticleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(NewsArticle entity)
        {
            await _unitOfWork.NewsArticle.AddAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteAsync(NewsArticle entity)
        {
            await _unitOfWork.NewsArticle.DeleteAsync(entity);
            await _unitOfWork.SaveChangeAsync();    
        }

        public async Task<IEnumerable<NewsArticle>> GenerateReportAsync(DateTime starDate, DateTime endDate)
        {
           return await _unitOfWork.NewsArticle.GenerateReportAsync(starDate, endDate);
        }

        public async Task<IEnumerable<NewsArticle>> GetAllByActiveAsync(bool status)
        {
            return await _unitOfWork.NewsArticle.GetAllByActiveAsync(status);   
        }

        public async Task<NewsArticle> GetAllByStaffAsync(int staffID)
        {
            return await _unitOfWork.NewsArticle.GetAllByStaffIdAsync(staffID);
        }

        public async Task<NewsArticle?> GetByIdAsync(int id)
        {
            return await _unitOfWork.NewsArticle.GetByIdAsync(id);
        }

        public async Task<IEnumerable<NewsArticle>> SearchNewsArticleAsync(string? title, int? categoryId, bool? isActive)
        {
            return await _unitOfWork.NewsArticle.SearchNewsArticleAsync(title, categoryId, isActive);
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
            return await _unitOfWork.NewsArticle.SearchNewsArticlePagedAsync(
                title, categoryId, isActive, page, pageSize, sortBy, isDescending);
        }

        public async Task UpdateAsync(NewsArticle entity)
        {
            await _unitOfWork.NewsArticle.UpdateAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
