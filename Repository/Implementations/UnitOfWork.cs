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
        private INewsTagRepository _newsTag;
        private ITagRepository _tag;

        public UnitOfWork(FUNewsManagementSystemDBContext context) => _context = context;
        public ISystemAccountRepository SystemAccount => _systemAccount ??= new SystemAccountRepository(_context);

        public ICategoryRepository Category => _category ??= new CategoryRepository(_context);
        public INewsArticleRepository NewsArticle => _newsArticle ??= new NewsArticleRepository(_context);

        public INewsTagRepository NewsTag => _newsTag ??= new NewsTagRepository(_context);

        public ITagRepository Tag => _tag ??= new TagRepository(_context);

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
