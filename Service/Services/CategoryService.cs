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
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(Category entity)
        {
            await _unitOfWork.Category.AddAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteAsync(Category entity)
        {
            await _unitOfWork.Category.DeleteAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public Task<IEnumerable<Category>> GetAllAsync()
        {
            return _unitOfWork.Category.GetAllAsync();
        }

        public Task<Category?> GetByIdAsync(int id)
        {
            return _unitOfWork.Category.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Category entity)
        {
            await _unitOfWork.Category.UpdateAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
