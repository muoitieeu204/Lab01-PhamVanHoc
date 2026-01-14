using Lab01.API.Responses;
using Lab01.Service.IServices;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;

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
            if(response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }
            return Ok(new ApiResponse<IEnumerable<Category>>
            {
                IsSuccess = true,
                Message = "Categories retrieve successfully",
                Data = response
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
                    Message = "Categories not found"
                });
            }
            return Ok(new ApiResponse<Category>
            {
                IsSuccess = true,
                Message = "Category retrieved successfully",
                Data = response
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] Category entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }
             await _categoryService.AddAsync(entity);
            return CreatedAtAction(
                nameof(GetByIdAsync),
                new {id = entity.CategoryID},
                new ApiResponse<Category>
            {
                IsSuccess = true,
                Message = "Category created successfully",
                Data = entity
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Category entity)
        {
            if(id != entity.CategoryID)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "ID mismatch"
                });
            }

            var response = await _categoryService.GetByIdAsync(id);
            if( response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            await _categoryService.UpdateAsync(entity);
            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "Category updated successfully"
            });
        }

        [HttpDelete("{id}")]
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
                Message = "Category Delete successfully"
            });

        }
    }
}
