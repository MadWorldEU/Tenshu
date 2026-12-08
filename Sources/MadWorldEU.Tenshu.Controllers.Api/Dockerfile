FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Sources/MadWorldEU.Tenshu.Controllers.Api/MadWorldEU.Tenshu.Controllers.Api.csproj", "Sources/MadWorldEU.Tenshu.Controllers.Api/"]
RUN dotnet restore "Sources/MadWorldEU.Tenshu.Controllers.Api/MadWorldEU.Tenshu.Controllers.Api.csproj"
COPY . .
WORKDIR "/src/Sources/MadWorldEU.Tenshu.Controllers.Api"
RUN dotnet build "./MadWorldEU.Tenshu.Controllers.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MadWorldEU.Tenshu.Controllers.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MadWorldEU.Tenshu.Controllers.Api.dll"]
