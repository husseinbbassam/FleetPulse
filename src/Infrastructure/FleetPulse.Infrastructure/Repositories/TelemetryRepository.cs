using Dapper;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;
using Npgsql;

namespace FleetPulse.Infrastructure.Repositories;

public class TelemetryRepository : BaseRepository
{
    public TelemetryRepository(IDbConnectionFactory connectionFactory) 
        : base(connectionFactory)
    {
    }

    public async Task InsertTelemetryAsync(VehicleTelemetry telemetry, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO telemetry_history 
                (vehicle_id, timestamp, latitude, longitude, speed, heading, odometer, fuel_level, engine_temperature, status)
            VALUES 
                (@VehicleId, @Timestamp, @Latitude, @Longitude, @Speed, @Heading, @Odometer, @FuelLevel, @EngineTemperature, @Status)";

        using var connection = await CreateConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(sql, telemetry, cancellationToken: cancellationToken));
    }

    public async Task BulkInsertTelemetryAsync(IEnumerable<VehicleTelemetry> telemetryBatch, CancellationToken cancellationToken = default)
    {
        using var connection = await CreateConnectionAsync(cancellationToken) as NpgsqlConnection;
        if (connection == null)
            throw new InvalidOperationException("Connection is not a NpgsqlConnection");

        // Use COPY for high-performance bulk insert
        const string copyCommand = @"COPY telemetry_history 
            (vehicle_id, timestamp, latitude, longitude, speed, heading, odometer, fuel_level, engine_temperature, status) 
            FROM STDIN (FORMAT BINARY)";

        await using var writer = await connection.BeginBinaryImportAsync(copyCommand, cancellationToken);

        foreach (var telemetry in telemetryBatch)
        {
            await writer.StartRowAsync(cancellationToken);
            await writer.WriteAsync(telemetry.VehicleId, cancellationToken);
            await writer.WriteAsync(telemetry.Timestamp, cancellationToken);
            await writer.WriteAsync(telemetry.Latitude, cancellationToken);
            await writer.WriteAsync(telemetry.Longitude, cancellationToken);
            await writer.WriteAsync(telemetry.Speed, cancellationToken);
            await writer.WriteAsync(telemetry.Heading, cancellationToken);
            await writer.WriteAsync(telemetry.Odometer, cancellationToken);
            await writer.WriteAsync(telemetry.FuelLevel, cancellationToken);
            await writer.WriteAsync(telemetry.EngineTemperature, cancellationToken);
            await writer.WriteAsync(telemetry.Status, cancellationToken);
        }

        await writer.CompleteAsync(cancellationToken);
    }

    public async Task<IEnumerable<VehicleTelemetry>> GetTelemetryByVehicleIdAsync(
        string vehicleId, 
        DateTime from, 
        DateTime to, 
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT vehicle_id, timestamp, latitude, longitude, speed, heading, 
                   odometer, fuel_level, engine_temperature, status
            FROM telemetry_history
            WHERE vehicle_id = @VehicleId 
              AND timestamp >= @From 
              AND timestamp <= @To
            ORDER BY timestamp DESC";

        using var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.QueryAsync<VehicleTelemetry>(
            new CommandDefinition(sql, new { VehicleId = vehicleId, From = from, To = to }, cancellationToken: cancellationToken));
    }

    public async Task<VehicleTelemetry?> GetLatestTelemetryAsync(string vehicleId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT vehicle_id, timestamp, latitude, longitude, speed, heading, 
                   odometer, fuel_level, engine_temperature, status
            FROM telemetry_history
            WHERE vehicle_id = @VehicleId
            ORDER BY timestamp DESC
            LIMIT 1";

        using var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<VehicleTelemetry>(
            new CommandDefinition(sql, new { VehicleId = vehicleId }, cancellationToken: cancellationToken));
    }

    public async Task<IEnumerable<VehicleTelemetry>> GetLast100PositionsAsync(string vehicleId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT vehicle_id, timestamp, latitude, longitude, speed, heading, 
                   odometer, fuel_level, engine_temperature, status
            FROM telemetry_history
            WHERE vehicle_id = @VehicleId
            ORDER BY timestamp DESC
            LIMIT 100";

        using var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.QueryAsync<VehicleTelemetry>(
            new CommandDefinition(sql, new { VehicleId = vehicleId }, cancellationToken: cancellationToken));
    }
}
