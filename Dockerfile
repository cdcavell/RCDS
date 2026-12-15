# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0.405@sha256:aff8e56307cc2389d1b07d60a2d9512402361d445be6e24630e1edf89ae50bcd AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["global.json", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]
COPY ["src/RCDS.Core/RCDS.Core.csproj", "src/RCDS.Core/"]
COPY ["src/RCDS.Core/packages.lock.json", "src/RCDS.Core/"]
COPY ["src/RCDS.Infrastructure/RCDS.Infrastructure.csproj", "src/RCDS.Infrastructure/"]
COPY ["src/RCDS.Infrastructure/packages.lock.json", "src/RCDS.Infrastructure/"]
COPY ["src/RCDS.Web/RCDS.Web.csproj", "src/RCDS.Web/"]
COPY ["src/RCDS.Web/packages.lock.json", "src/RCDS.Web/"]

RUN dotnet restore "src/RCDS.Web/RCDS.Web.csproj" --locked-mode

COPY . .

RUN dotnet publish "src/RCDS.Web/RCDS.Web.csproj" \
    --configuration $BUILD_CONFIGURATION \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false \
    /p:ContinuousIntegrationBuild=true

FROM mcr.microsoft.com/dotnet/aspnet:10.0-azurelinux3.0@sha256:1d1cc18e4952d44d45a89efb21b4f70bc8a1a9b64eccea575dcf5c1b2c99b2ea AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

COPY --from=build /app/publish .

RUN mkdir -p /app/Logs /app/data /app/data-protection-keys && chown -R $APP_UID:$APP_UID /app

USER $APP_UID

# Health probing is delegated to Docker Compose, Kubernetes, load balancers,
# or hosting infrastructure. Use /health/live and /health/ready.
HEALTHCHECK NONE

ENTRYPOINT ["dotnet", "RCDS.Web.dll"]
