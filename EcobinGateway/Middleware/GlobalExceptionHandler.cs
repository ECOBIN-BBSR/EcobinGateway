using Microsoft.AspNetCore.Diagnostics;

namespace EcobinGateway.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An unhandled exception occurred while processing {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        if (context.Response.HasStarted)
        {
            return false;
        }

        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        context.Response.ContentType = "application/json";

        var response = new
        {
            statusCode = StatusCodes.Status500InternalServerError,
            message = "An unexpected error occurred. Please try again later."
        };

        await context.Response.WriteAsJsonAsync(
            response,
            cancellationToken);

        return true;
    }
}
