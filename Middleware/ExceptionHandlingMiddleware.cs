using System.Net;
using System.Text.Json;

namespace TaskManagerApi.Middleware;

// Catches any unhandled exception and returns a clean JSON error.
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
        catch (Exception ex)
        {
            var (status, message) = ex switch
            {
                KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                ArgumentException    => (HttpStatusCode.BadRequest, ex.Message),
                _                    => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
            };

            if (status == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            else
                _logger.LogWarning("Handled {Type}: {Message}", ex.GetType().Name, ex.Message);

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                status = (int)status,
                error = message,
                traceId = context.TraceIdentifier
            }));
        }
    }
}
