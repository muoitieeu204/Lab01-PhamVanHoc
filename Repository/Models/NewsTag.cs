using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class NewsTag
    {
        [Key]
        public int NewsArticleID { get; set; }
        public int TagID { get; set; }

        public virtual Tag Tag { get; set; }
        public virtual NewsArticle NewsArticle { get; set; }
    }
}
