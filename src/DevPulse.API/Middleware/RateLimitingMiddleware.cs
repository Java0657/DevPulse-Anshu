using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using DevPulse.Core.DTOs;

namespace DevPulse.API.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly int _maxRequests;
    private readonly TimeSpan _window;
    private static readonly ConcurrentDictionary<string, Queue<DateTime>> RequestLog = new();

    public RateLimitingMiddleware(
        RequestDelegate next,
        ILogger<RateLimitingMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _maxRequests = configuration.GetValue("RateLimit:ContactMaxRequests", 5);
        _window = TimeSpan.FromMinutes(configuration.GetValue("RateLimit:ContactWindowMinutes", 10));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsContactPost(context))
        {
            var clientKey = GetClientKey(context);
            if (IsRateLimited(clientKey))
            {
                _logger.LogWarning("Rate limit exceeded for {ClientKey} on contact endpoint.", clientKey);

                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.ContentType = "application/json";

                var response = ApiResponse.Fail(
                    $"Too many contact requests. Please try again after {_window.TotalMinutes} minutes.");

                await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
                return;
            }

            RecordRequest(clientKey);
        }

        await _next(context);
    }

    private static bool IsContactPost(HttpContext context) =>
        context.Request.Method == HttpMethods.Post &&
        context.Request.Path.StartsWithSegments("/api/contact", StringComparison.OrdinalIgnoreCase);

    private static string GetClientKey(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private bool IsRateLimited(string clientKey)
    {
        if (!RequestLog.TryGetValue(clientKey, out var timestamps))
            return false;

        var cutoff = DateTime.UtcNow - _window;
        while (timestamps.Count > 0 && timestamps.Peek() < cutoff)
            timestamps.Dequeue();

        return timestamps.Count >= _maxRequests;
    }

    private void RecordRequest(string clientKey)
    {
        var timestamps = RequestLog.GetOrAdd(clientKey, _ => new Queue<DateTime>());
        lock (timestamps)
        {
            timestamps.Enqueue(DateTime.UtcNow);
        }
    }
}
