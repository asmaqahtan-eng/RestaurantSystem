using System.Text.Json;

namespace RestaurantSystem.API.Middleware;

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
        catch (InvalidOperationException ex)
        {
            // قواعد العمل (مثل: لا تحذف فئة فيها أصناف)
            _logger.LogWarning(ex, "Business rule violation: {Message}", ex.Message);
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            // أي خطأ غير متوقع
            _logger.LogError(ex, "Unhandled exception occurred.");
            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, "Something went wrong.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            message,
            errors = Array.Empty<string>()
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
