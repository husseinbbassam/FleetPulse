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
    private const int BatchSize = 100;
    private const int BatchTimeoutMs = 1000;
    private const int KafkaConsumeTimeoutMs = 1000;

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
            var batch = new List<VehicleTelemetry>();
            var lastBatchTime = DateTime.UtcNow;

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(TimeSpan.FromMilliseconds(KafkaConsumeTimeoutMs));
                    
                    if (consumeResult?.Message?.Value != null)
                    {
                        var telemetry = JsonSerializer.Deserialize<VehicleTelemetry>(consumeResult.Message.Value);
                        
                        if (telemetry != null)
                        {
                            batch.Add(telemetry);
                            
                            // Update Redis with current location (Geo-spatial)
                            await _locationCache.SetLocationAsync(
                                telemetry.VehicleId, 
                                telemetry.Latitude, 
                                telemetry.Longitude, 
                                stoppingToken);
                        }
                    }

                    // Process batch if it reaches size limit or timeout
                    var timeSinceLastBatch = (DateTime.UtcNow - lastBatchTime).TotalMilliseconds;
                    if (batch.Count >= BatchSize || (batch.Count > 0 && timeSinceLastBatch >= BatchTimeoutMs))
                    {
                        // Use bulk insert for high performance
                        await _telemetryRepository.BulkInsertTelemetryAsync(batch, stoppingToken);
                        
                        _logger.LogInformation(
                            "Processed batch of {Count} telemetry records in {Ms}ms", 
                            batch.Count, 
                            (int)timeSinceLastBatch);
                        
                        _consumer.Commit();
                        batch.Clear();
                        lastBatchTime = DateTime.UtcNow;
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Error consuming message from Kafka");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing telemetry batch");
                    // Clear the batch on error to prevent reprocessing bad data
                    batch.Clear();
                    lastBatchTime = DateTime.UtcNow;
                }
            }

            // Process any remaining items in the batch
            if (batch.Count > 0)
            {
                await _telemetryRepository.BulkInsertTelemetryAsync(batch, stoppingToken);
                _consumer.Commit();
            }
        }
        finally
        {
            _consumer.Close();
        }
    }
}
