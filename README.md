# FleetPulse

High-volume streaming and cloud-native orchestration backend system using **Dapper** for data access.

## Architecture Overview

FleetPulse is a high-scale backend system built with .NET 9 and C# 13, demonstrating proficiency in:
- High-volume streaming with **Kafka**
- Task-based messaging with **RabbitMQ**
- Data persistence with **PostgreSQL** and **Dapper**
- Real-time geo-spatial caching with **Redis**
- Cloud-native orchestration with **Kubernetes** and **GCP**

## Tech Stack

- **.NET 9** & **C# 13**: Modern .NET runtime and language features
- **Dapper**: Lightweight ORM for PostgreSQL data access
- **DbUp**: Database migration tool
- **Kafka**: High-throughput telemetry ingestion stream
- **RabbitMQ**: Reliable task-based messaging
- **PostgreSQL**: Relational database for master and telemetry data
- **Redis**: Geo-spatial caching for live vehicle locations
- **Kubernetes**: Container orchestration
- **Terraform**: Infrastructure as Code for GKE

## System Components

### 1. FleetPulse.IngestionService
**API Gateway for Telemetry Ingestion**
- Receives vehicle telemetry data (GPS, sensors)
- Validates and publishes to Kafka topic `vehicle-telemetry`
- High-throughput HTTP endpoint designed for scale
- Runs on port 5000 (HTTP) / 5001 (HTTPS)

**Endpoints:**
- `POST /api/telemetry` - Ingest single telemetry record
- `POST /api/telemetry/batch` - Ingest batch of telemetry records

### 2. FleetPulse.ProcessingWorker
**Kafka Consumer & Data Processor**
- Consumes telemetry from Kafka
- Persists telemetry to PostgreSQL using Dapper
- Updates Redis with current vehicle location using geo-spatial features
- Designed for horizontal scaling

### 3. FleetPulse.NotificationService
**RabbitMQ Consumer for Alerts**
- Consumes notification messages from RabbitMQ
- Processes alerts (e.g., over-speed, maintenance due)
- Extensible for email, SMS, push notifications

### 4. FleetPulse.Api
**Query Gateway**
- RESTful API for querying vehicle and telemetry data
- Uses Dapper for efficient database queries
- Redis integration for live location queries
- Runs on port 5002 (HTTP) / 5003 (HTTPS)

**Endpoints:**
- `GET /api/vehicles` - List all vehicles
- `GET /api/vehicles/{id}` - Get vehicle by ID
- `POST /api/vehicles` - Create new vehicle
- `GET /api/vehicles/{id}/location` - Get current location from Redis
- `GET /api/vehicles/{id}/telemetry` - Get historical telemetry
- `GET /api/vehicles/{id}/telemetry/latest` - Get latest telemetry
- `GET /api/vehicles/nearby?latitude={lat}&longitude={lon}&radiusKm={radius}` - Find nearby vehicles

### 5. FleetPulse.Migrations
**Database Migration Tool (DbUp)**
- Manages PostgreSQL schema migrations
- Embedded SQL scripts for version control
- Idempotent and safe to run multiple times

## Project Structure

```
FleetPulse/
├── src/
│   ├── Services/
│   │   ├── FleetPulse.IngestionService/      # Telemetry ingestion API
│   │   ├── FleetPulse.ProcessingWorker/      # Kafka consumer worker
│   │   ├── FleetPulse.NotificationService/   # RabbitMQ consumer worker
│   │   └── FleetPulse.Api/                   # Query API
│   ├── Infrastructure/
│   │   └── FleetPulse.Infrastructure/        # DbConnectionFactory, Repositories, Cache, Messaging
│   ├── Shared/
│   │   ├── FleetPulse.Shared.Models/         # Domain models
│   │   └── FleetPulse.Shared.Contracts/      # Interfaces
│   └── Migrations/
│       └── FleetPulse.Migrations/            # DbUp migrations
├── deploy/
│   ├── kubernetes/                           # K8s manifests
│   └── terraform/                            # GKE Terraform config
└── docker-compose.yml                        # Local infrastructure
```

## Getting Started

### Prerequisites

- .NET 9 SDK
- Docker & Docker Compose
- (Optional) kubectl for Kubernetes deployment
- (Optional) Terraform for GCP deployment

### Local Development Setup

1. **Clone the repository:**
```bash
git clone https://github.com/husseinbbassam/FleetPulse.git
cd FleetPulse
```

2. **Start infrastructure with Docker Compose:**
```bash
docker-compose up -d
```

This starts:
- PostgreSQL (port 5432)
- Redis (port 6379)
- Kafka + Zookeeper (ports 9092, 2181)
- RabbitMQ (ports 5672, 15672)

3. **Run database migrations:**
```bash
cd src/Migrations/FleetPulse.Migrations
dotnet run
```

4. **Start the services:**

**Terminal 1 - IngestionService:**
```bash
cd src/Services/FleetPulse.IngestionService
dotnet run
```

**Terminal 2 - ProcessingWorker:**
```bash
cd src/Services/FleetPulse.ProcessingWorker
dotnet run
```

**Terminal 3 - NotificationService:**
```bash
cd src/Services/FleetPulse.NotificationService
dotnet run
```

**Terminal 4 - API:**
```bash
cd src/Services/FleetPulse.Api
dotnet run
```

### Testing the System

1. **Create a vehicle:**
```bash
curl -X POST http://localhost:5002/api/vehicles \
  -H "Content-Type: application/json" \
  -d '{
    "licensePlate": "ABC123",
    "make": "Tesla",
    "model": "Model 3",
    "year": 2024,
    "vin": "5YJ3E1EA0NF123456"
  }'
```

2. **Ingest telemetry:**
```bash
curl -X POST http://localhost:5000/api/telemetry \
  -H "Content-Type: application/json" \
  -d '{
    "vehicleId": "<vehicle-id>",
    "latitude": 37.7749,
    "longitude": -122.4194,
    "speed": 65.5,
    "heading": 180,
    "odometer": 15000,
    "fuelLevel": 75.5,
    "engineTemperature": 195.5
  }'
```

3. **Query current location:**
```bash
curl http://localhost:5002/api/vehicles/<vehicle-id>/location
```

4. **Query historical telemetry:**
```bash
curl "http://localhost:5002/api/vehicles/<vehicle-id>/telemetry?from=2024-01-01&to=2024-12-31"
```

5. **Find nearby vehicles:**
```bash
curl "http://localhost:5002/api/vehicles/nearby?latitude=37.7749&longitude=-122.4194&radiusKm=10"
```

## Building and Running

### Build the solution:
```bash
dotnet build FleetPulse.sln
```

### Run tests (if available):
```bash
dotnet test FleetPulse.sln
```

## Docker Build

Build Docker images for each service:

```bash
# IngestionService
docker build -f src/Services/FleetPulse.IngestionService/Dockerfile -t fleetpulse/ingestion-service:latest .

# ProcessingWorker
docker build -f src/Services/FleetPulse.ProcessingWorker/Dockerfile -t fleetpulse/processing-worker:latest .

# NotificationService
docker build -f src/Services/FleetPulse.NotificationService/Dockerfile -t fleetpulse/notification-service:latest .

# API
docker build -f src/Services/FleetPulse.Api/Dockerfile -t fleetpulse/api:latest .
```

## Kubernetes Deployment

1. **Create namespace and deploy infrastructure:**
```bash
kubectl apply -f deploy/kubernetes/namespace.yaml
kubectl apply -f deploy/kubernetes/configmap.yaml
kubectl apply -f deploy/kubernetes/postgres.yaml
kubectl apply -f deploy/kubernetes/redis.yaml
kubectl apply -f deploy/kubernetes/kafka.yaml
kubectl apply -f deploy/kubernetes/rabbitmq.yaml
```

2. **Deploy applications:**
```bash
kubectl apply -f deploy/kubernetes/ingestion-service.yaml
kubectl apply -f deploy/kubernetes/processing-worker.yaml
kubectl apply -f deploy/kubernetes/notification-service.yaml
kubectl apply -f deploy/kubernetes/api.yaml
```

3. **Check deployment status:**
```bash
kubectl get pods -n fleetpulse
kubectl get services -n fleetpulse
```

## GCP/GKE Deployment

1. **Navigate to Terraform directory:**
```bash
cd deploy/terraform
```

2. **Initialize Terraform:**
```bash
terraform init
```

3. **Create `terraform.tfvars`:**
```hcl
project_id   = "your-gcp-project-id"
region       = "us-central1"
cluster_name = "fleetpulse-cluster"
```

4. **Deploy infrastructure:**
```bash
terraform apply
```

5. **Configure kubectl:**
```bash
gcloud container clusters get-credentials fleetpulse-cluster --region us-central1
```

6. **Deploy applications (as above)**

## Database Schema

### Vehicles Table
```sql
CREATE TABLE vehicles (
    id VARCHAR(50) PRIMARY KEY,
    license_plate VARCHAR(20) NOT NULL UNIQUE,
    make VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    year INTEGER NOT NULL,
    vin VARCHAR(17) NOT NULL UNIQUE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL
);
```

### Vehicle Telemetry Table
```sql
CREATE TABLE vehicle_telemetry (
    id BIGSERIAL PRIMARY KEY,
    vehicle_id VARCHAR(50) NOT NULL,
    timestamp TIMESTAMP NOT NULL,
    latitude DOUBLE PRECISION NOT NULL,
    longitude DOUBLE PRECISION NOT NULL,
    speed DOUBLE PRECISION NOT NULL,
    heading DOUBLE PRECISION NOT NULL,
    odometer DOUBLE PRECISION NOT NULL,
    fuel_level DOUBLE PRECISION NOT NULL,
    engine_temperature DOUBLE PRECISION NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Active',
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_vehicle_telemetry_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(id) ON DELETE CASCADE
);
```

## Key Features

### Dapper Integration
- **DbConnectionFactory**: Provides `NpgsqlConnection` instances
- **TelemetryRepository**: INSERT operations with CommandDefinition for cancellation support
- **VehicleRepository**: CRUD operations using Dapper
- Clean separation of concerns with repository pattern

### Kafka Streaming
- High-throughput telemetry ingestion
- Idempotent producer configuration
- Consumer groups for horizontal scaling
- Manual commit for reliability

### Redis Geo-Spatial
- `GEOADD` for storing vehicle locations
- `GEORADIUS` for proximity queries
- TTL-based caching (24 hours)

### RabbitMQ Messaging
- Durable queues
- Manual acknowledgment
- Retry logic with requeue

## Monitoring & Observability

- Structured logging with `ILogger`
- Kafka consumer lag monitoring
- PostgreSQL query performance
- Redis cache hit rates
- Kubernetes resource metrics

## License

[MIT](LICENSE)

## Contributors

Built as a demonstration of high-scale backend architecture.
