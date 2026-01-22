using Confluent.Kafka;
using FleetPulse.Infrastructure.Cache;
using FleetPulse.Infrastructure.Repositories;
using FleetPulse.Shared.Models;
using System.Text.Json;

namespace FleetPulse.ProcessingWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConsumer<string, string> _consumer;
    private readonly TelemetryRepository _telemetryRepository;
    private readonly RedisLocationCache _locationCache;

    public Worker(
        ILogger<Worker> logger,
        IConsumer<string, string> consumer,
        TelemetryRepository telemetryRepository,
        RedisLocationCache locationCache)
    {
        _logger = logger;
        _consumer = consumer;
        _telemetryRepository = telemetryRepository;
        _locationCache = locationCache;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe("vehicle-telemetry");
        
        _logger.LogInformation("ProcessingWorker started consuming from Kafka");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    
                    if (consumeResult?.Message?.Value != null)
                    {
                        var telemetry = JsonSerializer.Deserialize<VehicleTelemetry>(consumeResult.Message.Value);
                        
                        if (telemetry != null)
                        {
                            // Save to PostgreSQL using Dapper
                            await _telemetryRepository.InsertTelemetryAsync(telemetry, stoppingToken);
                            
                            // Update Redis with current location (Geo-spatial)
                            await _locationCache.SetLocationAsync(
                                telemetry.VehicleId, 
                                telemetry.Latitude, 
                                telemetry.Longitude, 
                                stoppingToken);
                            
                            _logger.LogInformation(
                                "Processed telemetry for vehicle {VehicleId} at ({Lat}, {Lon})", 
                                telemetry.VehicleId, 
                                telemetry.Latitude, 
                                telemetry.Longitude);
                            
                            _consumer.Commit(consumeResult);
                        }
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming message from Kafka");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing telemetry");
                }
            }
        }
        finally
        {
            _consumer.Close();
        }
    }
}
