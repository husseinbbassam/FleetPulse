FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Services/FleetPulse.Api/FleetPulse.Api.csproj", "Services/FleetPulse.Api/"]
COPY ["src/Infrastructure/FleetPulse.Infrastructure/FleetPulse.Infrastructure.csproj", "Infrastructure/FleetPulse.Infrastructure/"]
COPY ["src/Shared/FleetPulse.Shared.Models/FleetPulse.Shared.Models.csproj", "Shared/FleetPulse.Shared.Models/"]
COPY ["src/Shared/FleetPulse.Shared.Contracts/FleetPulse.Shared.Contracts.csproj", "Shared/FleetPulse.Shared.Contracts/"]
RUN dotnet restore "Services/FleetPulse.Api/FleetPulse.Api.csproj"
COPY src/ .
WORKDIR "/src/Services/FleetPulse.Api"
RUN dotnet build "FleetPulse.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FleetPulse.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FleetPulse.Api.dll"]
