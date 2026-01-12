using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Models
{
    public class Tag
    {
        [Key]
        public Guid TagID { get ; set; }
        public string? TagName { get; set; } 
        public string? Note {  get; set; }

        public virtual ICollection<NewsTag> NewsTag { get; set; }

    }
}
