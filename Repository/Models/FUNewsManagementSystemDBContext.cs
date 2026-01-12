using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class FUNewsManagementSystemDBContext : DbContext
    {
        public FUNewsManagementSystemDBContext(DbContextOptions<FUNewsManagementSystemDBContext> options) : base(options)
        {
            public DbSet<NewsTag> NewsTag { get; set; }
        public DbSet<Tag> Tag { get; set; }
        public DbSet<NewsArticle> NewsArticle { get; set; }
        public DbSet<Category> Categorie { get; set; }
        public DbSet<SystemAccount> SystemAccount { get; set; }
    }
}
}
