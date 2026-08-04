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
}
