namespace ProductoAPI.Presentation.Middleware;

using System.Diagnostics;
using ProductoAPI.Infrastructure.Logging;

/// <summary>
/// Middleware para registrar el tiempo de respuesta de cada request
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RequestLoggingService _loggingService;

    public RequestLoggingMiddleware(RequestDelegate next, RequestLoggingService loggingService)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _loggingService = loggingService ?? throw new ArgumentNullException(nameof(loggingService));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
            stopwatch.Stop();

            _loggingService.LogRequestDuration(
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds,
                context.Response.StatusCode);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _loggingService.LogError(
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds,
                context.Response.StatusCode,
                ex.Message);

            throw;
        }
    }
}
