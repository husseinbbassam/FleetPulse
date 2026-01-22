using FleetPulse.ProcessingWorker;
using FleetPulse.Infrastructure.Database;
using FleetPulse.Infrastructure.Repositories;
using FleetPulse.Infrastructure.Cache;
using FleetPulse.Shared.Contracts;
using Confluent.Kafka;
using StackExchange.Redis;

var builder = Host.CreateApplicationBuilder(args);

// Configure Kafka Consumer
var consumerConfig = new ConsumerConfig
{
    BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
    GroupId = "processing-worker-group",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false
};

builder.Services.AddSingleton<IConsumer<string, string>>(sp => 
    new ConsumerBuilder<string, string>(consumerConfig).Build());

// Configure PostgreSQL Connection
var connectionString = builder.Configuration["PostgreSQL:ConnectionString"] 
    ?? "Host=localhost;Port=5432;Database=fleetpulse;Username=postgres;Password=postgres";

builder.Services.AddSingleton<IDbConnectionFactory>(sp => 
    new DbConnectionFactory(connectionString));

builder.Services.AddSingleton<TelemetryRepository>();

// Configure Redis
var redisConnection = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => 
    ConnectionMultiplexer.Connect(redisConnection));

builder.Services.AddSingleton<RedisLocationCache>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
