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
    public class SystemAccountRepository : GenericRepository<SystemAccount>, ISystemAccountRepository
    {

        public SystemAccountRepository(FUNewsManagementSystemDBContext context) : base(context) { }
        public async Task<SystemAccount?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
