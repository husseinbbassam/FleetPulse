using Dapper;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;

namespace FleetPulse.Infrastructure.Repositories;

public class TelemetryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TelemetryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task InsertTelemetryAsync(VehicleTelemetry telemetry, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO vehicle_telemetry 
                (vehicle_id, timestamp, latitude, longitude, speed, heading, odometer, fuel_level, engine_temperature, status)
            VALUES 
                (@VehicleId, @Timestamp, @Latitude, @Longitude, @Speed, @Heading, @Odometer, @FuelLevel, @EngineTemperature, @Status)";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(sql, telemetry, cancellationToken: cancellationToken));
    }

    public async Task<IEnumerable<VehicleTelemetry>> GetTelemetryByVehicleIdAsync(
        string vehicleId, 
        DateTime from, 
        DateTime to, 
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT vehicle_id as VehicleId, timestamp, latitude, longitude, speed, heading, 
                   odometer, fuel_level as FuelLevel, engine_temperature as EngineTemperature, status
            FROM vehicle_telemetry
            WHERE vehicle_id = @VehicleId 
              AND timestamp >= @From 
              AND timestamp <= @To
            ORDER BY timestamp DESC";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        return await connection.QueryAsync<VehicleTelemetry>(
            new CommandDefinition(sql, new { VehicleId = vehicleId, From = from, To = to }, cancellationToken: cancellationToken));
    }

    public async Task<VehicleTelemetry?> GetLatestTelemetryAsync(string vehicleId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT vehicle_id as VehicleId, timestamp, latitude, longitude, speed, heading, 
                   odometer, fuel_level as FuelLevel, engine_temperature as EngineTemperature, status
            FROM vehicle_telemetry
            WHERE vehicle_id = @VehicleId
            ORDER BY timestamp DESC
            LIMIT 1";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<VehicleTelemetry>(
            new CommandDefinition(sql, new { VehicleId = vehicleId }, cancellationToken: cancellationToken));
    }
}
