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
        public IGenericRepository<Category> Category { get;}
        public IGenericRepository<NewsArticle> NewsArticle {  get;}
        public IGenericRepository<NewsTag> NewsTag {  get;}
        public IGenericRepository<Tag> Tag {  get;}

        Task<int> SaveChangeAsync();

    }
}
