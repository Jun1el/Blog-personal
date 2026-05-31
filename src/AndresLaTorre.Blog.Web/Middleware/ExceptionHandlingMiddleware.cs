using System.Net;

namespace AndresLaTorre.Blog.Web.Middleware;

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
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "text/html";

        await context.Response.WriteAsync(
            "<html><body style='background:#0a0a0f;color:#e0e0e0;font-family:monospace;" +
            "display:flex;justify-content:center;align-items:center;height:100vh;margin:0'>" +
            "<div style='text-align:center'>" +
            "<h1 style='color:#00d4ff'>500 - Error interno</h1>" +
            "<p>Algo salió mal. Por favor intenta más tarde.</p>" +
            "<a href='/' style='color:#8b5cf6'>Volver al inicio</a>" +
            "</div></body></html>");
    }
}
