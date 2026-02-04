using Lab01.API.Responses;
using System.Net;
using System.Text.Json;

namespace Lab01.API.Middlewares
{
 public class GlobalExceptionHandler
    {
  private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            _next = next;
     _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
   try
         {
    await _next(context);
            }
            catch (Exception ex)
     {
         _logger.LogError(ex, "An unhandled exception occurred");
          await HandleExceptionAsync(context, ex);
       }
        }

private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
         
     var response = new ApiResponse
            {
IsSuccess = false,
        Message = GetErrorMessage(exception)
   };

        context.Response.StatusCode = GetStatusCode(exception);

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
         {
  PropertyNamingPolicy = JsonNamingPolicy.CamelCase
     });

            return context.Response.WriteAsync(jsonResponse);
        }

        private static string GetErrorMessage(Exception exception)
        {
   return exception switch
            {
                KeyNotFoundException => "Resource not found",
             UnauthorizedAccessException => "Unauthorized access",
     ArgumentException => exception.Message,
   InvalidOperationException => exception.Message,
      _ => "An error occurred while processing your request"
};
      }

        private static int GetStatusCode(Exception exception)
        {
    return exception switch
            {
         KeyNotFoundException => (int)HttpStatusCode.NotFound,
  UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                ArgumentException => (int)HttpStatusCode.BadRequest,
         InvalidOperationException => (int)HttpStatusCode.BadRequest,
         _ => (int)HttpStatusCode.InternalServerError
            };
   }
    }
}
