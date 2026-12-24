# The migration service is a worker without HTTP endpoints, so the smaller runtime image is enough
FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["nuget.config", "."]
COPY ["Sources/MadWorldEU.Tenshu.Controllers.MigrationService/MigrationService.csproj", "Sources/MadWorldEU.Tenshu.Controllers.MigrationService/"]
COPY ["Sources/MadWorldEU.Tenshu.Infrastructures.Postgresql/Postgresql.csproj", "Sources/MadWorldEU.Tenshu.Infrastructures.Postgresql/"]
COPY ["Sources/MadWorldEU.Tenshu.Infrastructures.Database/Database.csproj", "Sources/MadWorldEU.Tenshu.Infrastructures.Database/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.Domain/Domain.csproj", "Sources/MadWorldEU.Tenshu.Core.Domain/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.BuildingBlocks/BuildingBlocks.csproj", "Sources/MadWorldEU.Tenshu.Core.BuildingBlocks/"]
RUN dotnet restore "Sources/MadWorldEU.Tenshu.Controllers.MigrationService/MigrationService.csproj"
COPY . .
WORKDIR "/src/Sources/MadWorldEU.Tenshu.Controllers.MigrationService"
RUN dotnet build "./MigrationService.csproj" -c "$BUILD_CONFIGURATION" -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MigrationService.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MadWorldEU.Tenshu.MigrationService.dll"]
