using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.FUNewsManagementSystem.Service.DTOs
{
    public class CreateSystemAccountDTO
    {
        [Required]
        [StringLength(255)]
        public string AccountName { get; set; } = string.Empty;
        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(5)]
        public string? AccountPassword { get; set; }

        [Required]
        public int Role {  get; set; }
    }
}
