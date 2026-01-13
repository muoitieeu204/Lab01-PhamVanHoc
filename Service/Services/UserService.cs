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
    internal class UserService : IUserService
    {
        private IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

    }
}
