namespace PUCITians_WEB.Middleware;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = DateTime.UtcNow;
        context.Response.OnStarting(() =>
        {
            var elapsed = (DateTime.UtcNow - started).TotalMilliseconds;
            context.Response.Headers["X-Response-Time-Ms"] = elapsed.ToString("0");
            return Task.CompletedTask;
        });

        await next(context);

        logger.LogInformation(
            "{Method} {Path} => {Status} in {Elapsed} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            (DateTime.UtcNow - started).TotalMilliseconds);
    }
}
