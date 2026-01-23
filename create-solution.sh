#!/bin/bash

# Create solution
dotnet new sln -n FleetPulse

# Create project directories
mkdir -p src/Services
mkdir -p src/Infrastructure
mkdir -p src/Shared
mkdir -p src/Migrations
mkdir -p deploy/kubernetes
mkdir -p deploy/terraform

# Create shared projects
dotnet new classlib -n FleetPulse.Shared.Models -f net9.0 -o src/Shared/FleetPulse.Shared.Models
dotnet new classlib -n FleetPulse.Shared.Contracts -f net9.0 -o src/Shared/FleetPulse.Shared.Contracts

# Create infrastructure project
dotnet new classlib -n FleetPulse.Infrastructure -f net9.0 -o src/Infrastructure/FleetPulse.Infrastructure

# Create migrations project
dotnet new console -n FleetPulse.Migrations -f net9.0 -o src/Migrations/FleetPulse.Migrations

# Create service projects
dotnet new webapi -n FleetPulse.IngestionService -f net9.0 -o src/Services/FleetPulse.IngestionService
dotnet new worker -n FleetPulse.ProcessingWorker -f net9.0 -o src/Services/FleetPulse.ProcessingWorker
dotnet new worker -n FleetPulse.NotificationService -f net9.0 -o src/Services/FleetPulse.NotificationService
dotnet new webapi -n FleetPulse.Api -f net9.0 -o src/Services/FleetPulse.Api

# Add projects to solution
dotnet sln add src/Shared/FleetPulse.Shared.Models/FleetPulse.Shared.Models.csproj
dotnet sln add src/Shared/FleetPulse.Shared.Contracts/FleetPulse.Shared.Contracts.csproj
dotnet sln add src/Infrastructure/FleetPulse.Infrastructure/FleetPulse.Infrastructure.csproj
dotnet sln add src/Migrations/FleetPulse.Migrations/FleetPulse.Migrations.csproj
dotnet sln add src/Services/FleetPulse.IngestionService/FleetPulse.IngestionService.csproj
dotnet sln add src/Services/FleetPulse.ProcessingWorker/FleetPulse.ProcessingWorker.csproj
dotnet sln add src/Services/FleetPulse.NotificationService/FleetPulse.NotificationService.csproj
dotnet sln add src/Services/FleetPulse.Api/FleetPulse.Api.csproj

echo "Solution structure created successfully!"
