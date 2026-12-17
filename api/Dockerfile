# syntax=docker/dockerfile:1

# Build with dotnet
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/TaskManager.Api.csproj ./
RUN dotnet restore

COPY src .
RUN dotnet publish TaskManager.Api.csproj -c Release -o /app/publish --no-restore

# Run with aspnet
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
USER app
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8000
EXPOSE 8000
ENTRYPOINT ["dotnet", "TaskManager.Api.dll"]
