using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class Category
    {
        [Key]
        public Guid CategoryID { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public Guid? ParentCategoryID { get; set; }
        public Boolean isActive { get; set; }

        public virtual Category ParentCategory { get; set; }
        public virtual ICollection<Category> ChildCategory { get; set; }
        public virtual ICollection<NewsArticle> NewsArticles { get; set; }
    }
}
