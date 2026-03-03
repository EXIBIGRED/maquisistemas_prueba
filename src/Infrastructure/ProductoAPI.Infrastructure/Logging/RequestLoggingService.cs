namespace ProductoAPI.Infrastructure.Logging;

using Serilog;

/// <summary>
/// Servicio de logging para registrar tiempos de respuesta
/// </summary>
public class RequestLoggingService
{
    private readonly ILogger _logger;

    public RequestLoggingService()
    {
        _logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File("logs/requests-.txt", 
                rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }

    public void LogRequestDuration(string method, string path, long durationMs, int statusCode)
    {
        var message = $"Method: {method}, Path: {path}, Duration: {durationMs}ms, StatusCode: {statusCode}";
        _logger.Information(message);
    }

    public void LogError(string method, string path, long durationMs, int statusCode, string error)
    {
        var message = $"Method: {method}, Path: {path}, Duration: {durationMs}ms, " +
                      $"StatusCode: {statusCode}, Error: {error}";
        _logger.Error(message);
    }
}
