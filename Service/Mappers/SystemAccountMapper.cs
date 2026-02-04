using Lab01.Service.DTOs;
using Microsoft.AspNetCore.Identity;
using PRN232.FUNewsManagementSystem.Service.DTOs;
using Repository.Models;

namespace Lab01.Service.Mappers
{
    public static class SystemAccountMapper
    {
        public static SystemAccountDto ToDto(SystemAccount account)
        {
            return new SystemAccountDto
            {
                AccountID = account.AccountID,
                AccountName = account.AccountName,
                Email = account.Email,
                Role = account.Role
            };
        }

        public static IEnumerable<SystemAccountDto> ToDto(IEnumerable<SystemAccount> accounts)
        {
            return accounts.Select(ToDto);
        }

        public static SystemAccount ToEntity(UpdateSystemAccountDTO dto)
        {
            return new SystemAccount
            {
                AccountName = dto.AccountName,
                Email = dto.Email,
                Role = dto.Role
            };
        }

        public static void UpdateEntity(SystemAccount entity, UpdateSystemAccountDTO dto)
        {
            entity.AccountName = dto.AccountName;
            entity.Email = dto.Email;
            entity.Role = dto.Role;
            if (!string.IsNullOrEmpty(dto.AccountPassword))
            {
                var passwordHasher = new PasswordHasher<SystemAccount>();
                entity.PasswordHash = passwordHasher.HashPassword(entity, dto.AccountPassword);
            }
        }
    }
}
