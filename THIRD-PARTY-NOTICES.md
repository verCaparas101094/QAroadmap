# Third-party notices

| Dependency | Purpose | Version | License | Source | Status |
|---|---|---:|---|---|---|
| .NET / Blazor WebAssembly | Runtime and UI framework | 10.0.4 | MIT | github.com/dotnet | Required |
| Microsoft.AspNetCore.Components.WebAssembly | Browser application framework | 10.0.4 | MIT | NuGet / dotnet | Required |
| Bootstrap | Responsive CSS foundation | 5.3.8 (template asset) | MIT | getbootstrap.com | Required |
| xUnit | Content validation tests | 2.9.3 | Apache-2.0 | xunit.net | Development |
| Microsoft.NET.Test.Sdk | Test execution | 18.3.0 | MIT | NuGet / microsoft | Development |
| coverlet.collector | Coverage collection | 8.0.1 | MIT | github.com/coverlet-coverage | Development |
| Nginx | Static container web server and SPA fallback | 1.27 Alpine image | BSD-2-Clause | nginx.org / Docker Hub official image | Deployment |
| Alpine Linux | Runtime container base | Image-managed | Multiple open-source licenses | alpine.org | Deployment |

No external fonts, photographs, icon packs, analytics, paid actions, or remote JavaScript are loaded. Visuals are original HTML/CSS/Razor components. The CI workflow uses only GitHub-authored standard actions; consult their repositories for MIT license notices.

## Brand and tool assets

No official LearningPortal logo file was available in the repository on 2026-08-04. `BrandLogo.razor` therefore uses a neutral `LP` text placeholder, not an imitation logo. Replace it with the supplied official asset at `QaRoadmap.Web/wwwroot/images/brand/learningportal-logo.svg` after documenting its source and usage terms.

Technology marks in `wwwroot/images/tools/` were retrieved unmodified on 2026-08-04 from the [Simple Icons repository](https://github.com/simple-icons/simple-icons), whose SVG data is released under CC0-1.0. Included filenames: `android.svg`, `androidstudio.svg`, `apachejmeter.svg`, `appium.svg`, `blazor.svg`, `bruno.svg`, `curl.svg`, `docker.svg`, `dotnet.svg`, `git.svg`, `github.svg`, `githubactions.svg`, `openapiinitiative.svg`, `podman.svg`, `selenium.svg`, `sqlite.svg`, and `swagger.svg`. Copyright and trademarks remain with their respective owners; inclusion does not imply endorsement. C#, Playwright, NUnit, and HttpClient use neutral text fallbacks because matching assets were unavailable from that source at retrieval time. UiAutomator2 uses the adjacent Android mark with its visible product name.
