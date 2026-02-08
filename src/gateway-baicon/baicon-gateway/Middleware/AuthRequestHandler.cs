namespace baicon_gateway.Middleware
{
    public class AuthRequestHandler(RequestDelegate next, ILogger<AuthRequestHandler> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<AuthRequestHandler> _logger = logger;
        private const string ApiKeyHeaderName = "X-API-KEY";

        public async Task Invoke(HttpContext context, IConfiguration configuration)
        {
            try
            {
                if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("API Key is missing");
                    return;
                }

                var validApiKey = configuration["ApiKey"];

                if (!string.Equals(extractedApiKey, validApiKey))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Invalid API Key");
                    return;
                }

                await _next.Invoke(context);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
            }
        }
    }
}
