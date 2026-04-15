namespace Taskflow_Web.Middleware;

/// <summary>
/// Eigen middleware: logt elke request (methode, pad, gebruiker) voor diagnose — opdracht logging + middleware.
/// </summary>
public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ILogger<RequestLoggingMiddleware> logger)
    {
        var user = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity!.Name
            : "(anoniem)";

        logger.LogInformation("HTTP {Method} {Path} — gebruiker: {User}",
            context.Request.Method,
            context.Request.Path.Value,
            user);

        await _next(context);
    }
}
