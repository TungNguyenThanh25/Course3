using System.Text.Json;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Validates Bearer tokens from incoming requests. Allows access only with valid tokens; returns 401 for invalid or missing tokens.
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public AuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();

        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            await WriteUnauthorizedAsync(context, "Missing or invalid Authorization header. Use: Authorization: Bearer <token>");
            return;
        }

        var token = authHeader["Bearer ".Length..].Trim();
        if (string.IsNullOrEmpty(token))
        {
            await WriteUnauthorizedAsync(context, "Token is required.");
            return;
        }

        var validToken = _configuration["Authentication:ValidBearerToken"];
        if (string.IsNullOrEmpty(validToken))
        {
            await WriteUnauthorizedAsync(context, "Authentication is not configured.");
            return;
        }

        if (!string.Equals(token, validToken, StringComparison.Ordinal))
        {
            await WriteUnauthorizedAsync(context, "Invalid token.");
            return;
        }

        await _next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var body = new { error = message };
        await context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}
