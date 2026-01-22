using Microsoft.AspNetCore.Mvc;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;

namespace FleetPulse.IngestionService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryController : ControllerBase
{
    private readonly IMessageProducer<VehicleTelemetry> _kafkaProducer;
    private readonly ILogger<TelemetryController> _logger;

    public TelemetryController(
        IMessageProducer<VehicleTelemetry> kafkaProducer,
        ILogger<TelemetryController> logger)
    {
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> IngestTelemetry([FromBody] VehicleTelemetry telemetry, CancellationToken cancellationToken)
    {
        try
        {
            telemetry.Timestamp = DateTime.UtcNow;
            
            await _kafkaProducer.ProduceAsync("vehicle-telemetry", telemetry, cancellationToken);
            
            _logger.LogInformation("Telemetry ingested for vehicle {VehicleId}", telemetry.VehicleId);
            
            return Accepted();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ingesting telemetry for vehicle {VehicleId}", telemetry.VehicleId);
            return StatusCode(500, "Error ingesting telemetry");
        }
    }

    [HttpPost("batch")]
    public async Task<IActionResult> IngestBatch([FromBody] List<VehicleTelemetry> telemetryBatch, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var telemetry in telemetryBatch)
            {
                telemetry.Timestamp = DateTime.UtcNow;
                await _kafkaProducer.ProduceAsync("vehicle-telemetry", telemetry, cancellationToken);
            }
            
            _logger.LogInformation("Batch of {Count} telemetry records ingested", telemetryBatch.Count);
            
            return Accepted();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ingesting telemetry batch");
            return StatusCode(500, "Error ingesting telemetry batch");
        }
    }
}
