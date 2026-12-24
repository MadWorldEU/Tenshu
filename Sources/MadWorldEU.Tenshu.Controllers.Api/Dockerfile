FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["nuget.config", "."]
COPY ["Sources/MadWorldEU.Tenshu.Controllers.Api/Api.csproj", "Sources/MadWorldEU.Tenshu.Controllers.Api/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.Application/Application.csproj", "Sources/MadWorldEU.Tenshu.Core.Application/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.Contracts/Contracts.csproj", "Sources/MadWorldEU.Tenshu.Core.Contracts/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.Domain/Domain.csproj", "Sources/MadWorldEU.Tenshu.Core.Domain/"]
COPY ["Sources/MadWorldEU.Tenshu.Core.BuildingBlocks/BuildingBlocks.csproj", "Sources/MadWorldEU.Tenshu.Core.BuildingBlocks/"]
COPY ["Sources/MadWorldEU.Tenshu.Infrastructures.Postgresql/Postgresql.csproj", "Sources/MadWorldEU.Tenshu.Infrastructures.Postgresql/"]
COPY ["Sources/MadWorldEU.Tenshu.Infrastructures.Database/Database.csproj", "Sources/MadWorldEU.Tenshu.Infrastructures.Database/"]
RUN dotnet restore "Sources/MadWorldEU.Tenshu.Controllers.Api/Api.csproj"
COPY . .
WORKDIR "/src/Sources/MadWorldEU.Tenshu.Controllers.Api"
RUN dotnet build "./Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MadWorldEU.Tenshu.Api.dll"]
