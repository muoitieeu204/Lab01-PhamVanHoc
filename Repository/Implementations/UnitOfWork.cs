using Lab01.Repository.Interfaces;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Repository.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FUNewsManagementSystemDBContext _context;
        private ISystemAccountRepository _systemAccount;
        private IGenericRepository<Category> _category;
        private IGenericRepository<NewsArticle> _newsArticle;
        private IGenericRepository<NewsTag> _newsTag;
        private IGenericRepository<Tag> _tag;

        public UnitOfWork(FUNewsManagementSystemDBContext context) => _context = context;
        public ISystemAccountRepository SystemAccount => _systemAccount ??= new SystemAccountRepository(_context);

        public IGenericRepository<Category> Category => _category ??= new GenericRepository<Category>(_context);

        public IGenericRepository<NewsArticle> NewsArticle => throw new NotImplementedException();

        public IGenericRepository<NewsTag> NewsTag => throw new NotImplementedException();

        public IGenericRepository<Tag> Tag => throw new NotImplementedException();

        public void Dispose() // tắt, xóa UnitOfWork
        {
            _context.Dispose();
            GC.SuppressFinalize(this); // học tìm hiểu thêm
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync(); 
        }
    }
}
