using Repository.Models;
namespace Lab01.Repository.Interfaces
{
    public interface ISystemAccountRepository : IGenericRepository<SystemAccount>
    {
        Task<SystemAccount> GetByEmailAsync(string email);
    }
}
