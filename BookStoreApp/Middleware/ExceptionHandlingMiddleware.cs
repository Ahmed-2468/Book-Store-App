using BookStoreApp.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Middleware;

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
        try { await _next(context); }
        catch (Exception ex)
        {
            var (status, title) = ex switch
            {
                NotFoundException => (404, ex.Message),
                BadRequestException => (400, ex.Message),
                ConflictException => (409, ex.Message),
                UnauthorizedAccessException => (401, ex.Message),
                ForbiddenException => (403, ex.Message),

                _ => (500, "An unexpected error occurred.")

            };
            if (status == 500) _logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title });

        }
    }

}