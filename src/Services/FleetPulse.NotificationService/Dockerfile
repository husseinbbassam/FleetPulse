FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Services/FleetPulse.NotificationService/FleetPulse.NotificationService.csproj", "Services/FleetPulse.NotificationService/"]
COPY ["src/Infrastructure/FleetPulse.Infrastructure/FleetPulse.Infrastructure.csproj", "Infrastructure/FleetPulse.Infrastructure/"]
COPY ["src/Shared/FleetPulse.Shared.Models/FleetPulse.Shared.Models.csproj", "Shared/FleetPulse.Shared.Models/"]
RUN dotnet restore "Services/FleetPulse.NotificationService/FleetPulse.NotificationService.csproj"
COPY src/ .
WORKDIR "/src/Services/FleetPulse.NotificationService"
RUN dotnet build "FleetPulse.NotificationService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FleetPulse.NotificationService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FleetPulse.NotificationService.dll"]
