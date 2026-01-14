using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Service.IServices
{
    public interface IUserService
    {
        Task<SystemAccount?> GetByIdAsync(int id);
        Task AddAsync(SystemAccount entity);
        Task UpdateAsync(SystemAccount entity);
        Task DeleteAsync(SystemAccount entity);
        Task<IEnumerable<SystemAccount>> GetAllAccountsAsync();
        Task<SystemAccount> GetAccountByAccountIDAsync(int accountId);
    }
}
