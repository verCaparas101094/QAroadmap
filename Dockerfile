# Build the standalone Blazor WebAssembly application.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.Config QaRoadmap.slnx ./
COPY QaRoadmap.Web/QaRoadmap.Web.csproj QaRoadmap.Web/
RUN dotnet restore QaRoadmap.Web/QaRoadmap.Web.csproj --configfile NuGet.Config

COPY QaRoadmap.Web/ QaRoadmap.Web/
RUN dotnet publish QaRoadmap.Web/QaRoadmap.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# Serve the generated static files with SPA fallback for direct route navigation.
FROM nginx:1.27-alpine AS runtime
ENV PORT=8080

COPY deploy/nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget --quiet --tries=1 --spider "http://127.0.0.1:${PORT}/" || exit 1

CMD ["nginx", "-g", "daemon off;"]
