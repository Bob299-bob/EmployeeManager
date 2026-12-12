
using Microsoft.AspNetCore.Http;

namespace Employee.API.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Prevent browsers from guessing the response content type
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";

            // Prevent the API from being displayed inside an iframe
            context.Response.Headers["X-Frame-Options"] = "DENY";

            // Control referrer information
            context.Response.Headers["Referrer-Policy"] = "no-referrer";

            // Disable unnecessary browser features
            context.Response.Headers["Permissions-Policy"] =
                "camera=(), microphone=(), geolocation=()";

            // Apply CSP to API responses, but not Swagger UI
            if (!context.Request.Path.StartsWithSegments("/swagger"))
            {
                context.Response.Headers["Content-Security-Policy"] =
                    "default-src 'none'; frame-ancestors 'none'; base-uri 'none'";
            }

            await _next(context);
        }
    }
}
