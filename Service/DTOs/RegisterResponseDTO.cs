using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.FUNewsManagementSystem.Service.DTOs
{
    public class RegisterResponseDTO
    {
        public int AccountID { get; set; }
        public string? AccountName { get; set; }
        public string? Email { get; set; }
        public int Role { get; set; }
        public string Message { get; set; } = "User registered successfully";
    }
}
