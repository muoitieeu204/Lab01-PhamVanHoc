using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class NewsArticle
    {
        [Key]
        public Guid NewsArticleID { get; set; }
        public string? NewsTitle { get; set; }
        public string? HeadLine { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? NewsContent { get; set; }
        public string? NewsSource { get; set; }
        public Guid CategoryID { get; set; }
        public bool NewsStatus { get; set; }
        public Guid CreatedById { get; set; }
        public Guid UpdatedById { get; set; }
        public DateTime ModifiedDate { get; set; }

        public virtual Category? Category { get; set; }


        public virtual SystemAccount? CreatedBy { get; set; }
        public virtual SystemAccount? UpdatedBy { get; set; }

        public virtual ICollection<NewsTag> NewsTag { get; set; }
    }
}
