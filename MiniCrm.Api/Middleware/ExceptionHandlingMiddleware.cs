using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Common.Exceptions;
using static System.Net.Mime.MediaTypeNames;

namespace MiniCrm.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;


        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch(Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var (status, title) = ex switch   // choose by type
            {
                NotFoundException => (404, "Not found"),
                ConflictException => (409, "Conflict"),
                ArgumentException => (400, "Invalid input"),
                _ => (500, "Server error")
            };

             if (status == 500)
            {
                _logger.LogError(ex, "Unhandled error on {Path}", context.Request.Path);
            }

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == 500 ? "Something went wrong. Please try again later." : ex.Message
            };

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
