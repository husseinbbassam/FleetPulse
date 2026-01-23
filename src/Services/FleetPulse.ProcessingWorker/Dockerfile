FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Services/FleetPulse.ProcessingWorker/FleetPulse.ProcessingWorker.csproj", "Services/FleetPulse.ProcessingWorker/"]
COPY ["src/Infrastructure/FleetPulse.Infrastructure/FleetPulse.Infrastructure.csproj", "Infrastructure/FleetPulse.Infrastructure/"]
COPY ["src/Shared/FleetPulse.Shared.Models/FleetPulse.Shared.Models.csproj", "Shared/FleetPulse.Shared.Models/"]
COPY ["src/Shared/FleetPulse.Shared.Contracts/FleetPulse.Shared.Contracts.csproj", "Shared/FleetPulse.Shared.Contracts/"]
RUN dotnet restore "Services/FleetPulse.ProcessingWorker/FleetPulse.ProcessingWorker.csproj"
COPY src/ .
WORKDIR "/src/Services/FleetPulse.ProcessingWorker"
RUN dotnet build "FleetPulse.ProcessingWorker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FleetPulse.ProcessingWorker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FleetPulse.ProcessingWorker.dll"]
