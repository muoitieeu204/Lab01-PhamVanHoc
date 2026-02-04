using Lab01.Repository.Interfaces;
using Lab01.Service.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232.FUNewsManagementSystem.Service.DTOs;
using PRN232.FUNewsManagementSystem.Service.IServices;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.FUNewsManagementSystem.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }
        public async Task<LoginResponseDTO?> LoginAsync(LoginDTO request)
        {
            var user = await _unitOfWork.SystemAccount.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return null;
            }

            var passwordHasher = new PasswordHasher<SystemAccount>();
            var verifyPassword = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verifyPassword == PasswordVerificationResult.Failed)
            {
                return null;
            }

            string token = CreateToken(user);

            var response = new LoginResponseDTO
            {
                Token = token,
                User = new SystemAccountDto
                {
                    Email = user.Email,
                    AccountName = user.AccountName,
                    Role = user.Role
                }
            };

            return response;
        }

        public async Task<RegisterResponseDTO?> RegisterAsync(CreateSystemAccountDTO request)
        {
            var existingUser = await _unitOfWork.SystemAccount.GetByEmailAsync(request.Email);
            if (existingUser != null) return null;

            var passwordHasher = new PasswordHasher<SystemAccount>();
            var hashedPassword = passwordHasher.HashPassword(null!, request.AccountPassword!);

            var newUser = new SystemAccount
            {
                AccountName = request.AccountName,
                Email = request.Email,
                PasswordHash = hashedPassword,
                Role = 3
            };

            await _unitOfWork.SystemAccount.AddAsync(newUser);
            await _unitOfWork.SaveChangeAsync();

            return new RegisterResponseDTO
            {
                AccountID = newUser.AccountID,
                AccountName = newUser.AccountName,
                Email = newUser.Email,
                Role = newUser.Role,
                Message = "Registration successful"
            };

        }

        private string CreateToken(SystemAccount user)
        {
            var claims = new List<Claim>
        {
             new Claim(ClaimTypes.NameIdentifier, user.AccountID.ToString()),
             new Claim(ClaimTypes.Email, user.Email),
             new Claim(ClaimTypes.Name, user.AccountName ?? user.Email),
             new Claim(ClaimTypes.Role, user.Role.ToString())
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["AppSettings:Token"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new JwtSecurityToken(
             issuer: _configuration["AppSettings:Issuer"],
             audience: _configuration["AppSettings:Audience"],
             claims: claims,
             expires: DateTime.UtcNow.AddDays(1),
             signingCredentials: creds
           );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
