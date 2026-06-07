using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // ── BEFORE the rest of the pipeline ───────────────────────────────

        // 1. Generate a short 8-character correlation ID
        var correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. Add X-Correlation-Id to the response BEFORE calling next
        //    (must be set before the response starts)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 3. Start the stopwatch
        var stopwatch = Stopwatch.StartNew();

        // 4. Log the incoming request
        _logger.LogInformation(
            "➡ START  {CorrelationId} | {Method} {Path}",
            correlationId,
            context.Request.Method,
            context.Request.Path);

        // ── Hand control to the next middleware ───────────────────────────
        await _next(context);

        // ── AFTER the rest of the pipeline returns ────────────────────────

        // 5. Stop the stopwatch
        stopwatch.Stop();

        // 6. Log the completed response
        _logger.LogInformation(
            "⬅ FINISH {CorrelationId} | {StatusCode} | {ElapsedMs}ms",
            correlationId,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}