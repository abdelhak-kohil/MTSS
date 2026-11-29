# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/MTSS.sln backend/Directory.Build.props backend/Directory.Packages.props backend/nuget.config ./backend/
COPY backend/src/MTSS.Domain/MTSS.Domain.csproj ./backend/src/MTSS.Domain/
COPY backend/src/MTSS.Application/MTSS.Application.csproj ./backend/src/MTSS.Application/
COPY backend/src/MTSS.Infrastructure/MTSS.Infrastructure.csproj ./backend/src/MTSS.Infrastructure/
COPY backend/src/MTSS.Simulation/MTSS.Simulation.csproj ./backend/src/MTSS.Simulation/
COPY backend/src/MTSS.Api/MTSS.Api.csproj ./backend/src/MTSS.Api/
COPY backend/src/MTSS.Cli/MTSS.Cli.csproj ./backend/src/MTSS.Cli/

RUN dotnet restore backend/src/MTSS.Api/MTSS.Api.csproj

COPY backend/src/ ./backend/src/
RUN dotnet publish backend/src/MTSS.Api/MTSS.Api.csproj -c Release -o /app/publish --no-restore
RUN dotnet publish backend/src/MTSS.Cli/MTSS.Cli.csproj -c Release -o /app/cli

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/* \
    && groupadd --gid 10001 mtss \
    && useradd --uid 10001 --gid mtss --shell /usr/sbin/nologin --create-home mtss \
    && mkdir -p /var/lib/mtss/uploads /var/lib/mtss/backups \
    && chown -R mtss:mtss /app /var/lib/mtss

COPY --from=build --chown=mtss:mtss /app/publish ./
COPY --from=build --chown=mtss:mtss /app/cli ./cli/

USER mtss
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD curl -fsS http://localhost:8080/api/v1/health/live || exit 1

ENTRYPOINT ["dotnet", "MTSS.Api.dll"]
