using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using QaRoadmap.Web;
using QaRoadmap.Web.Configuration;
using QaRoadmap.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<RoadmapService>(); builder.Services.AddScoped<ProjectService>(); builder.Services.AddScoped<ToolService>(); builder.Services.AddScoped<FaqService>(); builder.Services.AddScoped<PortalFeatureService>();
var portal = new LearningPortalOptions
{
    // Direct access is safe for trimmed WebAssembly production builds and avoids
    // reflection-based configuration binding during application startup.
    BaseUrl = builder.Configuration["LearningPortal:BaseUrl"] ?? "/learning-portal"
};
builder.Services.AddSingleton(portal);
builder.Services.AddSingleton<LearningPortalService>();

await builder.Build().RunAsync();
