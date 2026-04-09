using System.Text.Json;
using Domain.Errors;

namespace WebApp.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        string method = context.Request.Method;
        string path = context.Request.Path.Value ?? string.Empty;
        string query = context.Request.QueryString.Value ?? string.Empty;
        string traceId = context.TraceIdentifier;
        string? userId = context.User?.Identity?.IsAuthenticated == true
            ? context.User.FindFirst("sub")?.Value
            : null;
        
        try
        {
            await next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(
                ex,
                "Unauthorized access. Method={Method}, Path={Path}, Query={Query}, TraceId={TraceId}, UserId={UserId}",
                method, path, query, traceId, userId);
            await WriteError(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (EntityNotFoundException ex)
        {
            logger.LogInformation(
                ex,
                "Entity not found. Method={Method}, Path={Path}, Query={Query}, TraceId={TraceId}, UserId={UserId}, EntityType={EntityType}",
                method, path, query, traceId, userId, ex.EntityType.Name);
            await WriteError(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(
                ex,
                "Bad request argument. Method={Method}, Path={Path}, Query={Query}, TraceId={TraceId}, UserId={UserId}",
                method, path, query, traceId, userId);
            await WriteError(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unhandled exception. Method={Method}, Path={Path}, Query={Query}, TraceId={TraceId}, UserId={UserId}",
                method, path, query, traceId, userId);
            await WriteError(context, StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    private static async Task WriteError(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
            return;
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var payload = JsonSerializer.Serialize(new { error = message });
        await context.Response.WriteAsync(payload);
    }
}