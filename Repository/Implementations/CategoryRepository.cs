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
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(FUNewsManagementSystemDBContext context) : base(context) { }

        public override async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _dbSet
              .Include(c => c.ParentCategory)
 .ToListAsync();
}

        public override async Task<Category?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.ParentCategory)
           .FirstOrDefaultAsync(c => c.CategoryID == id);
        }
    }
}
