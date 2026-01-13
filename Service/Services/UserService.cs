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
        private readonly IGenericRepository<SystemAccount> _systemAccRepository; // Repo này là sysAccount mượn Generic => nên tạo riêng sysAccountRepository cho Repo
        private IUnitOfWork _unitOfWork;
        public UserService(IGenericRepository<SystemAccount> systemAccRepository, IUnitOfWork unitOfWork)
        {
            _systemAccRepository = systemAccRepository;
            _unitOfWork = unitOfWork;
        }

        public Task<SystemAccount?> GetAccountByAccountID(int accountId)
        {
            return _unitOfWork.SystemAccount.GetByIdAsync(accountId);
            //return _unitOfWork.SystemAccount.GetByEmail();
        }

        public Task<IEnumerable<SystemAccount>> GetAllAccounts()
        {
            return _unitOfWork.SystemAccount.GetAllAsync();
        }
    }
}
