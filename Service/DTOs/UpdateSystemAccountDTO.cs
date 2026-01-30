using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.FUNewsManagementSystem.Service.DTOs
{
    public class UpdateSystemAccountDTO
    {
        [Required]
        public int AccountID { get; set; }

        [Required]
        [StringLength(255)]
        public string? AccountName { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }

        [Required]
        [Range(1,3, ErrorMessage ="Role must between 1 and 3")]
        public int Role { get; set; }

        [MinLength(5)]
        public string? AccountPassword { get; set; }
    }
}
