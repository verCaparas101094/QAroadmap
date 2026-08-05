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
RUN dotnet restore QaRoadmap.slnx --configfile NuGet.Config

COPY QaRoadmap.Web/ QaRoadmap.Web/
COPY QaRoadmap.Tests/ QaRoadmap.Tests/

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
    --no-build \
    --no-restore \
    --output /app/publish

# Fail the image build if the public portal showcase was not published.
RUN test -f /app/publish/wwwroot/index.html \
    && test -f /app/publish/wwwroot/appsettings.json \
    && test -f /app/publish/wwwroot/images/portal/cropped/student-roadmaps-desktop-preview.png \
    && test -f /app/publish/wwwroot/images/portal/cropped/student-course-catalogue-desktop-preview.png \
    && test "$(find /app/publish/wwwroot/images/portal/cropped -maxdepth 1 -type f -name '*-preview.png' | wc -l)" -eq 10

# Serve the generated static files with SPA fallback for direct route navigation.
FROM nginx:1.27-alpine AS runtime
ARG SITE_RELEASE_VERSION=2026-08-05-runtime-stabilization-v3
ENV PORT=8080

LABEL org.opencontainers.image.title="QA Engineering Roadmap" \
      org.opencontainers.image.description="Public QA roadmap and LearningPortal preview" \
      org.opencontainers.image.source="repository-root" \
      org.opencontainers.image.version="${SITE_RELEASE_VERSION}"

COPY deploy/nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

EXPOSE 8080
STOPSIGNAL SIGQUIT
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget --quiet --tries=1 --spider "http://127.0.0.1:${PORT}/" || exit 1

CMD ["nginx", "-g", "daemon off;"]
