using Microsoft.EntityFrameworkCore;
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
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SystemAccount> SystemAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Configure Composite Key for NewsTag
            modelBuilder.Entity<NewsTag>()
                .HasKey(nt => new { nt.NewsArticleID, nt.TagID });

            // 2. Configure NewsTag relationships
            modelBuilder.Entity<NewsTag>()
                .HasOne(nt => nt.NewsArticle)
                .WithMany(na => na.NewsTag)
                .HasForeignKey(nt => nt.NewsArticleID);

            modelBuilder.Entity<NewsTag>()
                .HasOne(nt => nt.Tag)
                .WithMany(t => t.NewsTag)
                .HasForeignKey(nt => nt.TagID);

            // 3. Resolve multiple relationships to SystemAccount
            modelBuilder.Entity<NewsArticle>(entity =>
            {
                entity.HasOne(d => d.CreatedBy)
                      .WithMany()
                      .HasForeignKey(d => d.CreatedById)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(d => d.UpdatedBy)
                      .WithMany()
                      .HasForeignKey(d => d.UpdatedById)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // 4. Handle self-referencing relationship for Category
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.ChildCategory)
                .HasForeignKey(c => c.ParentCategoryID)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}

