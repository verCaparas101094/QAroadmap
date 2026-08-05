using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".wasm"] = "application/wasm";
contentTypes.Mappings[".json"] = "application/json";
contentTypes.Mappings[".webmanifest"] = "application/manifest+json";

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypes,
    OnPrepareResponse = context =>
    {
        // A Render redeploy must never combine a previous boot manifest with
        // newly fingerprinted framework files.
        context.Context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
    }
});

app.MapGet("/health", () => Results.Text("healthy", "text/plain"));
app.MapFallbackToFile("index.html", new StaticFileOptions
{
    ContentTypeProvider = contentTypes,
    OnPrepareResponse = context =>
        context.Context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate"
});

app.Run();
