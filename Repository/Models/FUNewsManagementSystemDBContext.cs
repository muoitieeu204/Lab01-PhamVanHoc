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
        public FUNewsManagementSystemDBContext(DbContextOptions<FUNewsManagementSystemDBContext> options) : base(options) { }
        public DbSet<NewsTag> NewsTags { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<NewsArticle> NewsArticle { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SystemAccount> SystemAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Configure Composite Key for NewsTag
            modelBuilder.Entity<NewsTag>()
                .HasKey(nt => new { nt.NewsArticleID, nt.TagID });

            // 2. Resolve multiple relationships to SystemAccount
            modelBuilder.Entity<NewsArticle>(entity =>
            {
                // Link CreatedBy navigation to CreatedById foreign key
                entity.HasOne(d => d.CreatedBy)
                      .WithMany() // Or .WithMany(p => p.CreatedArticles) if you added the collection to SystemAccount
                      .HasForeignKey(d => d.CreatedById)
                      .OnDelete(DeleteBehavior.NoAction); // Prevents circular delete paths

                // Link UpdatedBy navigation to UpdatedById foreign key
                entity.HasOne(d => d.UpdatedBy)
                      .WithMany()
                      .HasForeignKey(d => d.UpdatedById)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // 3. Handle self-referencing relationship for Category
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.ChildCategory)
                .HasForeignKey(c => c.ParentCategoryID)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}

