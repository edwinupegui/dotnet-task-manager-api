using System.Text;
using Microsoft.AspNetCore.Http;

namespace TaskManagement.Api.Middlewares;

public class BasicAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public BasicAuthMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (path.Contains("swagger") || path.Contains("openapi") || path.Contains("scalar"))
        {
            await _next(context);
            return;
        }

        if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            var headerValue = authHeader.ToString();
            if (headerValue.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var encodedCredentials = headerValue["Basic ".Length..].Trim();
                    var credentialBytes = Convert.FromBase64String(encodedCredentials);
                    var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                    if (credentials.Length == 2)
                    {
                        var username = credentials[0];
                        var password = credentials[1];

                        var validUsername = _configuration["BasicAuth:Username"];
                        var validPassword = _configuration["BasicAuth:Password"];

                        if (username == validUsername && password == validPassword)
                        {
                            await _next(context);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.Headers.Append("WWW-Authenticate", "Basic realm=\"TaskManagement\"");
        await context.Response.WriteAsync("Unauthorized");
    }
}
