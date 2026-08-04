using System.Net.Http.Json;using QaRoadmap.Web.Configuration;using QaRoadmap.Web.Models;
namespace QaRoadmap.Web.Services;
public abstract class JsonContentService<T>(HttpClient http,string path){private IReadOnlyList<T>? cache;public async Task<IReadOnlyList<T>> GetAsync(CancellationToken token=default){if(cache is not null)return cache;try{cache=await http.GetFromJsonAsync<List<T>>(path,token)??[];}catch(Exception ex)when(ex is HttpRequestException or System.Text.Json.JsonException){throw new InvalidOperationException($"Unable to load {path}.",ex);}return cache;}}
public sealed class RoadmapService(HttpClient h):JsonContentService<RoadmapStage>(h,"data/roadmap.json"); public sealed class ProjectService(HttpClient h):JsonContentService<ProjectSummary>(h,"data/projects.json"); public sealed class ToolService(HttpClient h):JsonContentService<ToolDefinition>(h,"data/tools.json"); public sealed class FaqService(HttpClient h):JsonContentService<FaqItem>(h,"data/faqs.json"); public sealed class PortalFeatureService(HttpClient h):JsonContentService<PortalFeature>(h,"data/portal-features.json");
public sealed class LearningPortalService(LearningPortalOptions options)
{
    public string Url => string.IsNullOrWhiteSpace(options.BaseUrl) ? "/learning-portal" : options.BaseUrl;

    public bool IsExternal => Uri.TryCreate(Url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
