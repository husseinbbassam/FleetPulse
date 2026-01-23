using Dapper;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;

namespace FleetPulse.Infrastructure.Repositories;

public class VehicleRepository : BaseRepository
{
    public VehicleRepository(IDbConnectionFactory connectionFactory)
        : base(connectionFactory)
    {
    }

    public async Task<Vehicle?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT id, license_plate, make, model, year, vin, driver_name,
                   created_at, updated_at
            FROM vehicles
            WHERE id = @Id";

        using var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Vehicle>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT id, license_plate, make, model, year, vin, driver_name,
                   created_at, updated_at
            FROM vehicles
            ORDER BY created_at DESC";

        using var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.QueryAsync<Vehicle>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task InsertAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO vehicles (id, license_plate, make, model, year, vin, driver_name, created_at)
            VALUES (@Id, @LicensePlate, @Make, @Model, @Year, @VIN, @DriverName, @CreatedAt)";

        using var connection = await CreateConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(sql, vehicle, cancellationToken: cancellationToken));
    }
}
