using FleetPulse.Infrastructure.Database;
using FleetPulse.Infrastructure.Repositories;
using FleetPulse.Infrastructure.Cache;
using FleetPulse.Shared.Contracts;
using StackExchange.Redis;

// Configure Dapper Snake_Case mapping
DapperSnakeCaseMapper.Configure();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure PostgreSQL Connection
var connectionString = builder.Configuration["PostgreSQL:ConnectionString"] 
    ?? "Host=localhost;Port=5432;Database=fleetpulse;Username=postgres;Password=postgres";

builder.Services.AddSingleton<IDbConnectionFactory>(sp => 
    new DbConnectionFactory(connectionString));

builder.Services.AddSingleton<VehicleRepository>();
builder.Services.AddSingleton<TelemetryRepository>();

// Configure Redis
var redisConnection = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => 
    ConnectionMultiplexer.Connect(redisConnection));

builder.Services.AddSingleton<RedisLocationCache>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
