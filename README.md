# QA Engineering Roadmap

A responsive public information website and practical guide to software testing and test automation. It is the informational companion to the separate LearningPortal application.

For the complete course sequence, learner prerequisites, completion criteria, portfolio guidance, and a presentation talk track, see [QA-ROADMAP-GUIDE.md](QA-ROADMAP-GUIDE.md).

## Features

- Nine content-driven roadmap tracks with distinct command-center visuals and curricula
- Playwright, `HttpClient`, Appium, NUnit, CI/CD, and professional workflow examples
- Search and local filtering for tracks and nine portfolio projects
- Configurable LearningPortal access, roadmap overview panel, light-default/dark/system themes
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

## Docker and Render Web Service

The repository includes a multi-stage [Dockerfile](Dockerfile). Its Linux SDK stage restores the solution, builds it, runs all tests, and publishes the Blazor application. The runtime stage serves only the generated static files from Nginx. A failed test stops the container build before deployment. The build also verifies that all ten cropped LearningPortal screenshots were published. The included Nginx configuration returns `index.html` for application routes, so direct navigation to `/roadmap`, `/projects`, track pages, and `/learning-portal/preview` works. Release coordination files (`index.html`, `appsettings.json`, and `blazor.boot.json`) are never cached across deployments; fingerprinted framework assets retain long-lived caching. The published image includes the optimized LearningPortal preview crops under `wwwroot/images/portal/cropped`; the larger source-only screenshot folder is excluded from the Docker build context.

Build and test locally:

```bash
docker build -t qa-engineering-roadmap .
docker run --rm -p 8080:8080 qa-engineering-roadmap
```

Open `http://localhost:8080`. The container health endpoint is `http://localhost:8080/health`.

### Deploy to Render from a repository

1. Push this repository to GitHub or GitLab.
2. In Render, select **New → Blueprint** and connect the repository.
3. Render detects `render.yaml`, builds `Dockerfile`, and checks `/health`.
4. Select the free instance type if Render still offers it for your account and region.
5. Deploy and verify `/`, `/roadmap`, and `/roadmap/web-testing` directly.

Alternatively, create a **Web Service**, select the Docker runtime, and keep these settings:

- Dockerfile path: `./Dockerfile`
- Docker build context: `.`
- Health check path: `/health`
- Port: Render supplies `PORT`; the container defaults to `8080`

No database, persistent disk, secret, or paid add-on is required. Render pricing and free-service limits can change, so verify current limits before deployment.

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

Project content is available for your own use; choose and add a repository license before redistribution. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). The official LearningPortal logo remains a documented placeholder until an approved asset and brand-use terms are supplied.
