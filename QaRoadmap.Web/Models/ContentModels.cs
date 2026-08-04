namespace QaRoadmap.Web.Models;
public sealed record RoadmapStage(int Order,string Slug,string Title,string ShortDescription,string FullDescription,string Difficulty,string Duration,string Accent,string Category,IReadOnlyList<string> Skills,IReadOnlyList<string> Tools,IReadOnlyList<CourseModule> Modules,IReadOnlyList<ProjectSummary> Projects);
public sealed record CourseModule(string Title,string Description,IReadOnlyList<string> Topics);
public sealed record ProjectSummary(string Slug,string Title,string Difficulty,string Duration,string Description,string TestingType,IReadOnlyList<string> Skills,IReadOnlyList<string> Tools,IReadOnlyList<string> Deliverables,int TestsPassed=0);
public sealed record FaqItem(string Question,string Answer);
public sealed record PortalFeature(string Title,string Description,string Icon,bool Planned=false);
public sealed record ToolDefinition(string Name,string Category,string LicenseType,string Description,bool IsRequired,string? FreeTierNote);
