# QA Command Center

A responsive, static Blazor WebAssembly learning website that turns modern QA engineering into a connected path: **Learn → Practice → Automate → Execute → Build a Portfolio**.

## Features

- Nine content-driven roadmap tracks with distinct command-center visuals and curricula
- Playwright, `HttpClient`, Appium, NUnit, CI/CD, and professional workflow examples
- Search and local filtering for tracks and nine portfolio projects
- Configurable Learning Portal CTA, dashboard mockup, light/dark/system themes
- Keyboard navigation, visible focus, reduced motion, responsive 320px layouts
- Cached JSON data services with loading, error, and empty states
- No database, backend, tracking, remote fonts, stock photos, or paid dependency

## Technology

.NET 10, standalone Blazor WebAssembly, C#, Razor, Bootstrap 5, CSS, minimal JavaScript, xUnit.

## Run locally

Prerequisite: .NET SDK 10.0.204 or a compatible .NET 10 SDK.

```bash
dotnet restore QaRoadmap.slnx
dotnet run --project QaRoadmap.Web
```

Open the HTTPS address printed by the CLI. Run checks with:

```bash
dotnet build QaRoadmap.slnx
dotnet test QaRoadmap.slnx
dotnet publish QaRoadmap.Web/QaRoadmap.Web.csproj -c Release
```

Production static files are written to `QaRoadmap.Web/bin/Release/net10.0/publish/wwwroot`.

## Content and configuration

- Edit roadmap, project, tool, FAQ, and portal content in `QaRoadmap.Web/wwwroot/data/`.
- Change the portal URL in `QaRoadmap.Web/wwwroot/appsettings.json`. The default is `/learning-portal`; absolute URLs open in a safe new tab.
- Add a track by adding a unique ordered entry to `roadmap.json`; the `/roadmap/{slug}` route renders it automatically.
- Add or refine visuals with Razor/CSS in `QaRoadmap.Web/Components/`; keep meaningful labels and reduced-motion behavior.

## Static deployment

### Cloudflare Pages

Build command: `dotnet publish QaRoadmap.Web/QaRoadmap.Web.csproj -c Release`

Output directory: `QaRoadmap.Web/bin/Release/net10.0/publish/wwwroot`

The included `404.html` copy is created after publish by the CI workflow for SPA route fallback. In Cloudflare Pages, unknown paths also fall back to the root application when no top-level `404.html` override is configured.

### GitHub Pages

Publish the `wwwroot` output as the Pages artifact. For a repository subpath, change `<base href="/">` in `index.html` to the repository path and copy `index.html` to `404.html` after publish.

### Render Static Site

Use the same publish command/output directory and configure rewrite `/*` → `/index.html` with status 200.

### Local static preview

Serve the published `wwwroot` with any free SPA-capable static server; configure unknown routes to return `index.html`.

## Free Tooling and Cost Policy

Required curriculum tools are open source: .NET, C#, Playwright, NUnit, Bruno OSS, Appium, UiAutomator2, SQLite, JMeter, Git, and Android tooling. GitHub Free/Actions and Cloudflare Pages have usage limits; monitor usage and use local or self-hosted alternatives to avoid overages. Docker Desktop is optional and only appropriate under its free-use terms; Podman or Docker Engine are alternatives. Pricing can change, but the roadmap itself requires no paid subscription or credit card.

## Accessibility

The site uses semantic regions, one H1 per route, a skip link, keyboard-operable controls, visible focus, labeled illustrations and filters, non-color status text, responsive code scrolling, and `prefers-reduced-motion` support.

## Screenshots

Add release screenshots here after deployment: homepage dashboard, roadmap filters, track curriculum, and project repositories.

## License and notices

Project content is available for your own use; choose and add a repository license before redistribution. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Future improvements may include a hosted learner account system, persisted progress, and community discussions; these are not represented as available today.
