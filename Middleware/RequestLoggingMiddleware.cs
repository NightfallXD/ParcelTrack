
using System.Diagnostics;

namespace ParcelTrack.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Generate a unique request ID.
            string requestId = Guid.NewGuid()
                .ToString("N")
                .Substring(0, 8);

            // Add the ID to the response before processing continues.
            context.Response.Headers["X-Request-Id"] = requestId;

            // Start measuring the request processing time.
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                // Pass the request to the next middleware.
                await _next(context);
            }
            finally
            {
                // Stop measuring the processing time.
                stopwatch.Stop();

                // Record the request details in the console.
                _logger.LogInformation(
                    "[{RequestId}] {Method} {Path} -> {StatusCode} in {ElapsedMilliseconds} ms",
                    requestId,
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds
                );
            }
        }
    }
}
