using Lab01.API.Responses;
using Lab01.Service.DTOs;
using Lab01.Service.IServices;
using Lab01.Service.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Lab01.API.Controllers
{
    [ApiController]
    [Route("api/newsarticle")]
    public class NewsArticleController : ControllerBase
    {
        private readonly INewsArticleService _newsArticleService;

        public NewsArticleController(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllByActiveAsync([FromQuery] bool status = true)
        {
            var response = await _newsArticleService.GetAllByActiveAsync(status);
            if (response == null || !response.Any())
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "News articles not found"
                });
            }

            var dtoResponse = NewsArticleMapper.ToDto(response);
            return Ok(new ApiResponse<IEnumerable<NewsArticleDto>>
            {
                IsSuccess = true,
                Message = "News articles retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _newsArticleService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "News article not found"
                });
            }

            var dtoResponse = NewsArticleMapper.ToDto(response);
            return Ok(new ApiResponse<NewsArticleDto>
            {
                IsSuccess = true,
                Message = "News article retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchNewsArticleAsync(
[FromQuery] string? title,
         [FromQuery] int? categoryId,
  [FromQuery] bool? isActive)
        {
            var response = await _newsArticleService.SearchNewsArticleAsync(title, categoryId, isActive);
            if (response == null || !response.Any())
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "No news articles found matching the criteria"
                });
            }

            var dtoResponse = NewsArticleMapper.ToDto(response);
            return Ok(new ApiResponse<IEnumerable<NewsArticleDto>>
            {
                IsSuccess = true,
                Message = "News articles retrieved successfully",
                Data = dtoResponse
            });
        }

        [HttpGet("staff/{staffId}")]
        public async Task<IActionResult> GetAllByStaffAsync(int staffId)
        {
            try
            {
                var response = await _newsArticleService.GetAllByStaffAsync(staffId);
                if (response == null)
                {
                    return NotFound(new ApiResponse
                    {
                        IsSuccess = false,
                        Message = "News articles not found for this staff"
                    });
                }

                var dtoResponse = NewsArticleMapper.ToDto(response);
                return Ok(new ApiResponse<NewsArticleDto>
                {
                    IsSuccess = true,
                    Message = "News articles retrieved successfully",
                    Data = dtoResponse
                });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("report")]
        public async Task<IActionResult> GenerateReportAsync(
 [FromQuery] DateTime startDate,
    [FromQuery] DateTime endDate)
        {
            var response = await _newsArticleService.GenerateReportAsync(startDate, endDate);
            if (response == null || !response.Any())
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "No news articles found for the specified date range"
                });
            }

            var dtoResponse = NewsArticleMapper.ToDto(response);
            return Ok(new ApiResponse<IEnumerable<NewsArticleDto>>
            {
                IsSuccess = true,
                Message = "Report generated successfully",
                Data = dtoResponse
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CreateNewsArticleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }

            var entity = NewsArticleMapper.ToEntity(dto);
            await _newsArticleService.AddAsync(entity);

            var createdArticle = await _newsArticleService.GetByIdAsync(entity.NewsArticleID);
            var dtoResponse = NewsArticleMapper.ToDto(createdArticle);

            return Ok(new ApiResponse<NewsArticleDto>
            {
                IsSuccess = true,
                Message = "News article created successfully",
                Data = dtoResponse
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateNewsArticleDto dto)
        {
            if (id != dto.NewsArticleID)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "ID mismatch"
                });
            }

            var existingArticle = await _newsArticleService.GetByIdAsync(id);
            if (existingArticle == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "News article not found"
                });
            }

            var entity = NewsArticleMapper.ToEntity(dto);
            entity.CreatedById = existingArticle.CreatedById;
            entity.CreatedDate = existingArticle.CreatedDate;

            await _newsArticleService.UpdateAsync(entity);

            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "News article updated successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var response = await _newsArticleService.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "News article not found"
                });
            }

            await _newsArticleService.DeleteAsync(response);

            return Ok(new ApiResponse
            {
                IsSuccess = true,
                Message = "News article deleted successfully"
            });
        }
    }
}
