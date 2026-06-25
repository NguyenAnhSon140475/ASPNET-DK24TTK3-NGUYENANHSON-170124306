using System.Net;
using Serilog;

namespace MedicalBooking.Web.Middleware;

/// <summary>
/// Global exception handler middleware that catches unhandled exceptions,
/// logs them via Serilog, and returns appropriate error responses.
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            // Handle non-exception status codes
            if (!context.Response.HasStarted)
            {
                switch (context.Response.StatusCode)
                {
                    case (int)HttpStatusCode.NotFound:
                        if (!IsApiRequest(context))
                        {
                            context.Response.Clear();
                            context.Response.StatusCode = 404;
                            context.Request.Path = "/Home/NotFound";
                            await _next(context);
                        }
                        break;

                    case (int)HttpStatusCode.Forbidden:
                        if (!IsApiRequest(context))
                        {
                            context.Response.Clear();
                            context.Response.StatusCode = 403;
                            context.Request.Path = "/Home/AccessDenied";
                            await _next(context);
                        }
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled exception occurred. Path: {Path}, Method: {Method}",
                context.Request.Path, context.Request.Method);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        if (IsApiRequest(context))
        {
            context.Response.ContentType = "application/json";
            var response = new
            {
                StatusCode = 500,
                Message = "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.",
                Detail = context.RequestServices.GetService<IHostEnvironment>()?.IsDevelopment() == true
                    ? exception.Message
                    : null
            };
            await context.Response.WriteAsJsonAsync(response);
        }
        else
        {
            context.Response.Redirect("/Home/Error");
        }
    }

    private static bool IsApiRequest(HttpContext context)
    {
        return context.Request.Path.StartsWithSegments("/api")
               || context.Request.Headers["Accept"].ToString().Contains("application/json")
               || context.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }
}
