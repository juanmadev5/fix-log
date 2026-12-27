# Used by Visual Studio in fast mode (Debug) and as the base of the final image.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
# Npgsql probes GSSAPI on connect; without this library the runtime logs a load error at startup.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
# The rolling log files are written here by the unprivileged user.
RUN mkdir logs && chown $APP_UID logs
USER $APP_UID
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0.101 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /repo
COPY ["global.json", "Directory.Build.props", ".editorconfig", "./"]
COPY ["src/Api.csproj", "src/packages.lock.json", "src/"]
RUN dotnet restore "src/Api.csproj" --locked-mode
COPY src src
COPY db db

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "src/Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "fix-log-api.dll"]
