using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class SystemAccount
    {
        public Guid AccountID { get; set; } 
        public string? AccountName { get; set; }
        public string? Email { get; set; }
        public int Role{ get; set; }
        public string? AccountPassword { get; set; }

        public virtual ICollection<NewsArticle> NewsArticles { get; set; }

    }
}
