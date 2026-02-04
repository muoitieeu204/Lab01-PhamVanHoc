using PRN232.FUNewsManagementSystem.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.FUNewsManagementSystem.Service.IServices
{
    public interface IAuthService
    {
        Task<RegisterResponseDTO?> RegisterAsync(CreateSystemAccountDTO request);
        Task<LoginResponseDTO?> LoginAsync(LoginDTO request);
    }
}
