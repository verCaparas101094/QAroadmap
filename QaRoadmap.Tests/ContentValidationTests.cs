using System.Text.Json;
using QaRoadmap.Web.Configuration;
using QaRoadmap.Web.Models;
using QaRoadmap.Web.Services;

namespace QaRoadmap.Tests;

public sealed class ContentValidationTests
{
    static readonly JsonSerializerOptions Json = new(){PropertyNameCaseInsensitive=true};
    static string Data(string file)=>Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../QaRoadmap.Web/wwwroot/data",file));
    static List<T> Load<T>(string file)=>JsonSerializer.Deserialize<List<T>>(File.ReadAllText(Data(file)),Json)!;

    [Fact] public void Roadmap_is_complete_ordered_and_unique(){var x=Load<RoadmapStage>("roadmap.json");Assert.Equal(9,x.Count);Assert.Equal(Enumerable.Range(1,9),x.Select(s=>s.Order));Assert.Equal(x.Count,x.Select(s=>s.Slug).Distinct().Count());Assert.All(x,s=>{Assert.False(string.IsNullOrWhiteSpace(s.Title));Assert.NotEmpty(s.Modules);Assert.NotEmpty(s.Tools);});}
    [Fact] public void Required_routes_have_content(){var slugs=Load<RoadmapStage>("roadmap.json").Select(x=>x.Slug);Assert.Subset(slugs.ToHashSet(),new[]{"qa-foundations","technical-foundations","web-testing","api-testing","mobile-testing","automation","qa-workflow","professional-skills","bonus-courses"}.ToHashSet());}
    [Fact] public void Projects_are_unique_and_complete(){var x=Load<ProjectSummary>("projects.json");Assert.Equal(9,x.Count);Assert.Equal(x.Count,x.Select(p=>p.Slug).Distinct().Count());Assert.All(x,p=>{Assert.NotEmpty(p.Deliverables);Assert.NotEmpty(p.Tools);Assert.True(p.TestsPassed>0);});}
    [Fact] public void Required_tools_are_free_or_open(){var x=Load<ToolDefinition>("tools.json");Assert.All(x.Where(t=>t.IsRequired),t=>Assert.Contains(t.LicenseType,new[]{"MIT","Apache-2.0","Free service tier"}));}
    [Fact] public void Portal_url_defaults_to_internal_route(){var service=new LearningPortalService(new LearningPortalOptions());Assert.Equal("/learning-portal",service.Url);Assert.False(service.IsExternal);}
    [Theory]
    [InlineData("/learning-portal", false)]
    [InlineData("learning-portal", false)]
    [InlineData("https://learning.example.com", true)]
    [InlineData("http://localhost:7080", true)]
    public void Portal_external_detection_is_platform_independent(string url, bool expected)
    {
        var service = new LearningPortalService(new LearningPortalOptions { BaseUrl = url });
        Assert.Equal(expected, service.IsExternal);
    }
    [Fact] public void Public_brand_has_no_obsolete_or_fake_dashboard_content(){var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../QaRoadmap.Web"));var files=Directory.GetFiles(root,"*.razor",SearchOption.AllDirectories).Where(x=>!x.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"));var content=string.Join("\n",files.Select(File.ReadAllText));Assert.DoesNotContain("QA Command Center",content);Assert.DoesNotContain("LearningDashboardMockup",content);Assert.DoesNotContain("day streak",content);Assert.DoesNotContain("admin sidebar",content,StringComparison.OrdinalIgnoreCase);}
    [Fact] public void Theme_is_light_by_default_and_dark_is_available(){var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../QaRoadmap.Web/wwwroot"));var html=File.ReadAllText(Path.Combine(root,"index.html"));var css=File.ReadAllText(Path.Combine(root,"css/app.css"));Assert.Contains("||'light'",html);Assert.Contains("html[data-theme=dark]",css);}
    [Fact] public void Brand_and_tool_fallbacks_are_documented(){var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../.."));var notices=File.ReadAllText(Path.Combine(root,"THIRD-PARTY-NOTICES.md"));Assert.Contains("neutral `LP` text placeholder",notices);Assert.Contains("Simple Icons repository",notices);}
}
