using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

if (args.Length != 4 
    || args[0] != "--port" 
    || !int.TryParse(args[1], out var port)
    || args[2] != "--origin" 
    || !Uri.TryCreate(args[3], UriKind.Absolute, out var origin))
{
    Console.WriteLine("Usage: caching-proxy --port <number> --origin <url>");
    return;
    //port = 3000;
    //origin = new Uri("http://dummyjson.com");
}

if (args.Length == 1 && args[0] == "--clear-cache")
{
    using var client = new HttpClient();

    var response = await client.PostAsync(
        "http://localhost:3000/clear-cache",
        null
    );

    Console.WriteLine(await response.Content.ReadAsStringAsync());

    return;
}


Console.WriteLine($"Starting proxy on port {port}, origin {origin}...");

var builder = WebApplication.CreateBuilder(args);
//builder.WebHost.UseUrls($"http://localhost:{port}");

var app = builder.Build();
var proxy = new CachingProxy(origin);

app.Map("/", () => "Hello from the caching proxy!"); // Test route
//app.MapGet("/{**path}", (string path) => $"Proxying to {origin}/{path}");
app.MapGet("/{**path}", (string path, HttpContext ctx) => proxy.HandleGet(path, ctx));

app.MapGet("/clear-cache", () =>
{
    proxy.ClearCache();
    return Results.Ok("Cache cleared");
});

app.Run($"http://localhost:{port}"); // Blocks until Ctrl+C