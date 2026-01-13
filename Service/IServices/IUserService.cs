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
        Task<IEnumerable<SystemAccount>> GetAllAccounts();
        Task<SystemAccount> GetAccountByAccountID(int accountId);
    }
}
