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
        private ICategoryRepository _category;
        private INewsArticleRepository _newsArticle;
        private IGenericRepository<NewsTag> _newsTag;
        private IGenericRepository<Tag> _tag;

        public UnitOfWork(FUNewsManagementSystemDBContext context) => _context = context;
        public ISystemAccountRepository SystemAccount => _systemAccount ??= new SystemAccountRepository(_context);

        public ICategoryRepository Category => _category ??= new CategoryRepository(_context);

        public INewsArticleRepository NewsArticle => new NewsArticleRepository(_context);

        public IGenericRepository<NewsTag> NewsTag => new GenericRepository<NewsTag>(_context);

        public IGenericRepository<Tag> Tag => new GenericRepository<Tag>(_context);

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
