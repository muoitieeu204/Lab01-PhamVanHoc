using Lab01.API.Responses;
using Lab01.Service.DTOs;
using Lab01.Service.IServices;
using Lab01.Service.Mappers;
using Microsoft.AspNetCore.Mvc;
using PRN232.FUNewsManagementSystem.Service.DTOs;

namespace Lab01.API.Controllers
{
    [ApiController]
    [Route("api/systemaccount")]
    public class SystemAccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public SystemAccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("/api/systemaccounts")]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _userService.GetAllAccountsAsync();
            if (response == null || !response.Any())
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "System accounts not found"
                });
            }


            var dtoResponse = SystemAccountMapper.ToDto(response);
            return Ok(new ApiResponse<IEnumerable<SystemAccountDto>>
            {
                IsSuccess = true,
                Message = "System accounts retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _userService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "System account not found"
                });
            }

            var dtoResponse = SystemAccountMapper.ToDto(response);
            return Ok(new ApiResponse<SystemAccountDto>
            {
                IsSuccess = true,
                Message = "System account retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CreateSystemAccountDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }

            var entity = SystemAccountMapper.ToEntity(dto);
            await _userService.AddAsync(entity);

            var dtoResponse = SystemAccountMapper.ToDto(entity);
            return Ok(new ApiResponse<SystemAccountDto>
            {
                IsSuccess = true,
                Message = "System account created successfully",
                Data = dtoResponse
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateSystemAccountDTO dto)
        {
            if (id != dto.AccountID)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "ID mismatch"
                });
            }

            var response = await _userService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "System account not found"
                });
            }

            SystemAccountMapper.UpdateEntity(response, dto);
            await _userService.UpdateAsync(response);

            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "System account updated successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var response = await _userService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "System account not found"
                });
            }

            await _userService.DeleteAsync(response);

            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "System account deleted successfully"
            });
        }
    }
}
