# Build the standalone Blazor WebAssembly application.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ARG BUILD_CONFIGURATION=Release
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1 \
    NUGET_XMLDOC_MODE=skip

COPY NuGet.Config QaRoadmap.slnx THIRD-PARTY-NOTICES.md ./
COPY QaRoadmap.Web/QaRoadmap.Web.csproj QaRoadmap.Web/
COPY QaRoadmap.Tests/QaRoadmap.Tests.csproj QaRoadmap.Tests/
COPY deploy/RenderHost/RenderHost.csproj deploy/RenderHost/
RUN dotnet restore QaRoadmap.slnx --configfile NuGet.Config

COPY QaRoadmap.Web/ QaRoadmap.Web/
COPY QaRoadmap.Tests/ QaRoadmap.Tests/
COPY deploy/RenderHost/ deploy/RenderHost/

# Validate on Linux before creating the deployable static site.
RUN dotnet build QaRoadmap.slnx \
    --configuration ${BUILD_CONFIGURATION} \
    --no-restore \
    && dotnet test QaRoadmap.slnx \
    --configuration ${BUILD_CONFIGURATION} \
    --no-build \
    --no-restore

RUN dotnet publish QaRoadmap.Web/QaRoadmap.Web.csproj \
    --configuration ${BUILD_CONFIGURATION} \
    --no-restore \
    --output /app/publish

RUN dotnet publish deploy/RenderHost/RenderHost.csproj \
    --configuration ${BUILD_CONFIGURATION} \
    --no-restore \
    --output /app/host

# Fail the image build if the public portal showcase was not published.
RUN test -f /app/publish/wwwroot/index.html \
    && test -f /app/publish/wwwroot/appsettings.json \
    && test -f /app/publish/wwwroot/images/portal/cropped/student-roadmaps-desktop-preview.png \
    && test -f /app/publish/wwwroot/images/portal/cropped/student-course-catalogue-desktop-preview.png \
    && test "$(find /app/publish/wwwroot/images/portal/cropped -maxdepth 1 -type f -name '*-preview.png' | wc -l)" -eq 10

# Serve the static WebAssembly output from a Render-compatible .NET host.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
ARG SITE_RELEASE_VERSION=2026-08-05-render-host-v6
ENV PORT=10000 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false \
    DOTNET_EnableDiagnostics=0

LABEL org.opencontainers.image.title="QA Engineering Roadmap" \
      org.opencontainers.image.description="Public QA roadmap and LearningPortal preview" \
      org.opencontainers.image.source="repository-root" \
      org.opencontainers.image.version="${SITE_RELEASE_VERSION}"

WORKDIR /app
COPY --from=build /app/host ./
COPY --from=build /app/publish/wwwroot ./wwwroot

EXPOSE 10000
ENTRYPOINT ["dotnet", "RenderHost.dll"]
