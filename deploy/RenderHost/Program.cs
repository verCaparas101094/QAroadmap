using Microsoft.AspNetCore.StaticFiles;

// Render's shared container environment can have a very small inotify quota.
// This static host never needs appsettings hot reload, so prevent the default
// host builder from allocating file-system watchers before it is created.
Environment.SetEnvironmentVariable("DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE", "false");

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".wasm"] = "application/wasm";
// Blazor downloads ICU globalization data during startup. Unknown extensions
// are rejected by static-file middleware, leaving the boot screen incomplete.
contentTypes.Mappings[".dat"] = "application/octet-stream";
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
