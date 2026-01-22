using Confluent.Kafka;
using FleetPulse.Infrastructure.Messaging;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Kafka Producer
var kafkaConfig = new ProducerConfig
{
    BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
    Acks = Acks.Leader,
    EnableIdempotence = true,
    MaxInFlight = 5,
    CompressionType = CompressionType.Snappy
};

builder.Services.AddSingleton<IMessageProducer<VehicleTelemetry>>(sp => 
    new KafkaProducer<VehicleTelemetry>(kafkaConfig));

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
