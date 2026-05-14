// See https://aka.ms/new-console-template for more information

using Microsoft.AspNetCore.Http;

public class CachingProxy
{
    private readonly Uri _origin;
    private readonly Dictionary<string, CachedResponse> _cache = new();

    public record CachedResponse(byte[] Body, string ContentType);

    public CachingProxy(Uri origin) => _origin = origin;

    public async Task<IResult> HandleGet(string path, HttpContext ctx)
    {
        var key = $"GET:/{path}{ctx.Request.QueryString}";
        Console.WriteLine($"Request: {key}");

        if (_cache.TryGetValue(key, out var cached))
        {
            Console.WriteLine("🎯 CACHE HIT!");
            ctx.Response.Headers["X-Cache"] = "HIT";
            return Results.Bytes(
                cached.Body,
                contentType: cached.ContentType
                );
        }

        Console.WriteLine("📡 MISS: Fetching origin...");

        using var client = new HttpClient();
        var originUrl = new Uri(_origin, path + ctx.Request.QueryString);
        var response = await client.GetAsync(originUrl);
        var body = await response.Content.ReadAsByteArrayAsync();
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";

        ctx.Response.Headers["X-Cache"] = "MISS";

        _cache[key] = new CachedResponse(body, contentType);
        Console.WriteLine(_cache.Keys.ToList());
        return Results.Bytes(
            body,
            contentType: contentType
            );
    }

    public void ClearCache()
    {
        _cache.Clear();
        Console.WriteLine("🧹 Cache cleared");
    }
}