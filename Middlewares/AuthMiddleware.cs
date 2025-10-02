public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    private readonly string _apiKey;

    public AuthMiddleware(RequestDelegate next, IConfiguration config)
    {
        _apiKey = config["API_KEY"] ?? "default_api_key";
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api/private"))
        {
            if (!context.Request.Headers.ContainsKey("X-API-KEY"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized: API key is missing.");
                return;
            }
            else
            {
                var apiKey = context.Request.Headers["X-API-KEY"].ToString();
                if (apiKey != _apiKey)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized: Invalid API key.");
                    return;
                }
            }
        }

        await _next(context);
    }
}
