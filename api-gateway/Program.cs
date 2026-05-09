using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 10
            }));
});

var app = builder.Build();

app.UseRateLimiter();

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower();

    var isAuthEndpoint = path != null && path.StartsWith("/api/auth");
    var isSwaggerEndpoint = path != null && path.Contains("swagger");

    if (!isAuthEndpoint && !isSwaggerEndpoint)
    {
        if (!context.Request.Headers.ContainsKey("X-Tenant-Id"))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("X-Tenant-Id header zorunludur.");
            return;
        }
    }

    await next();
});

app.MapReverseProxy();

app.Run();