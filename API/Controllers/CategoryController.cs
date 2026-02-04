using Lab01.API.Responses;
using Lab01.Service.DTOs;
using Lab01.Service.IServices;
using Lab01.Service.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lab01.API.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoryService.GetAllAsync();
            if (response == null || !response.Any())
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            var dtoResponse = CategoryMapper.ToDto(response);
            return Ok(new ApiResponse<IEnumerable<CategoryDto>>
            {
                IsSuccess = true,
                Message = "Categories retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _categoryService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            var dtoResponse = CategoryMapper.ToDto(response);
            return Ok(new ApiResponse<CategoryDto>
            {
                IsSuccess = true,
                Message = "Category retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddAsync([FromBody] CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }

            var entity = CategoryMapper.ToEntity(dto);
            await _categoryService.AddAsync(entity);

            var dtoResponse = CategoryMapper.ToDto(entity);
            return Ok(new ApiResponse<CategoryDto>
            {
                IsSuccess = true,
                Message = "Category created successfully",
                Data = dtoResponse
            });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCategoryDto dto)
        {
            if (id != dto.CategoryID)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "ID mismatch"
                });
            }

            var response = await _categoryService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            CategoryMapper.UpdateEntity(response, dto);
            await _categoryService.UpdateAsync(response);

            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "Category updated successfully"
            });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var response = await _categoryService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            await _categoryService.DeleteAsync(response);
            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "Category deleted successfully"
            });

        }
    }
}
