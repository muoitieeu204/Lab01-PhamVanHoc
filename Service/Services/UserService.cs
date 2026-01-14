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
    public class UserService : IUserService
    {
        private IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(SystemAccount entity)
        {
            await _unitOfWork.SystemAccount.AddAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteAsync(SystemAccount entity)
        {
            await _unitOfWork.SystemAccount.DeleteAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public Task<SystemAccount?> GetAccountByAccountIDAsync(int accountId)
        {
            return _unitOfWork.SystemAccount.GetByIdAsync(accountId);
            //return _unitOfWork.SystemAccount.GetByEmail();
        }

        public Task<IEnumerable<SystemAccount>> GetAllAccountsAsync()
        {
            return _unitOfWork.SystemAccount.GetAllAsync();
        }

        public Task<SystemAccount?> GetByIdAsync(int id)
        {
            return _unitOfWork.SystemAccount.GetByIdAsync(id);
        }

        public async Task UpdateAsync(SystemAccount entity)
        {
            await _unitOfWork.SystemAccount.UpdateAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
