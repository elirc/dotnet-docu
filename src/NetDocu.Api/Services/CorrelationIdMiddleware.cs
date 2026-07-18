namespace NetDocu.Api.Services;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        const string header = "X-Correlation-Id";
        var correlationId = context.Request.Headers.TryGetValue(header, out var incoming)
            ? incoming.ToString()
            : Guid.NewGuid().ToString("N");

        context.TraceIdentifier = correlationId;
        context.Response.Headers[header] = correlationId;
        await next(context);
    }
}
