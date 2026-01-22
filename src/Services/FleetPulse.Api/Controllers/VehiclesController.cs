using Microsoft.AspNetCore.Mvc;
using FleetPulse.Infrastructure.Repositories;
using FleetPulse.Infrastructure.Cache;
using FleetPulse.Shared.Models;

namespace FleetPulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly VehicleRepository _vehicleRepository;
    private readonly TelemetryRepository _telemetryRepository;
    private readonly RedisLocationCache _locationCache;
    private readonly ILogger<VehiclesController> _logger;

    public VehiclesController(
        VehicleRepository vehicleRepository,
        TelemetryRepository telemetryRepository,
        RedisLocationCache locationCache,
        ILogger<VehiclesController> logger)
    {
        _vehicleRepository = vehicleRepository;
        _telemetryRepository = telemetryRepository;
        _locationCache = locationCache;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var vehicles = await _vehicleRepository.GetAllAsync(cancellationToken);
        return Ok(vehicles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
        if (vehicle == null)
            return NotFound();
        
        return Ok(vehicle);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vehicle vehicle, CancellationToken cancellationToken)
    {
        vehicle.Id = Guid.NewGuid().ToString();
        vehicle.CreatedAt = DateTime.UtcNow;
        
        await _vehicleRepository.InsertAsync(vehicle, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle);
    }

    [HttpGet("{id}/location")]
    public async Task<IActionResult> GetCurrentLocation(string id, CancellationToken cancellationToken)
    {
        var location = await _locationCache.GetLocationAsync(id, cancellationToken);
        
        if (location == null)
            return NotFound("No current location found");
        
        return Ok(new { VehicleId = id, Latitude = location.Value.Latitude, Longitude = location.Value.Longitude });
    }

    [HttpGet("{id}/telemetry")]
    public async Task<IActionResult> GetTelemetry(
        string id, 
        [FromQuery] DateTime? from, 
        [FromQuery] DateTime? to, 
        CancellationToken cancellationToken)
    {
        var fromDate = from ?? DateTime.UtcNow.AddDays(-1);
        var toDate = to ?? DateTime.UtcNow;
        
        var telemetry = await _telemetryRepository.GetTelemetryByVehicleIdAsync(id, fromDate, toDate, cancellationToken);
        
        return Ok(telemetry);
    }

    [HttpGet("{id}/telemetry/latest")]
    public async Task<IActionResult> GetLatestTelemetry(string id, CancellationToken cancellationToken)
    {
        var telemetry = await _telemetryRepository.GetLatestTelemetryAsync(id, cancellationToken);
        
        if (telemetry == null)
            return NotFound("No telemetry found");
        
        return Ok(telemetry);
    }

    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearbyVehicles(
        [FromQuery] double latitude, 
        [FromQuery] double longitude, 
        [FromQuery] double radiusKm = 10, 
        CancellationToken cancellationToken = default)
    {
        var vehicleIds = await _locationCache.GetNearbyVehiclesAsync(latitude, longitude, radiusKm, cancellationToken);
        return Ok(vehicleIds);
    }
}
