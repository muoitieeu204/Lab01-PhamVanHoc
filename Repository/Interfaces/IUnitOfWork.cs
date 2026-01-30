    using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Repository.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        public ISystemAccountRepository SystemAccount { get;} 
        public ICategoryRepository Category { get;}
        public INewsArticleRepository NewsArticle {  get;}
        public INewsTagRepository NewsTag {  get;}
        public ITagRepository Tag {  get;}

        Task<int> SaveChangeAsync();

    }
}
