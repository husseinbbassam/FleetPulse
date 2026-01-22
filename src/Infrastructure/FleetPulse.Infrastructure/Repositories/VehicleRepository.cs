using Dapper;
using FleetPulse.Shared.Contracts;
using FleetPulse.Shared.Models;

namespace FleetPulse.Infrastructure.Repositories;

public class VehicleRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public VehicleRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<Vehicle?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT id, license_plate as LicensePlate, make, model, year, vin as VIN, 
                   created_at as CreatedAt, updated_at as UpdatedAt
            FROM vehicles
            WHERE id = @Id";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Vehicle>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT id, license_plate as LicensePlate, make, model, year, vin as VIN, 
                   created_at as CreatedAt, updated_at as UpdatedAt
            FROM vehicles
            ORDER BY created_at DESC";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        return await connection.QueryAsync<Vehicle>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task InsertAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO vehicles (id, license_plate, make, model, year, vin, created_at)
            VALUES (@Id, @LicensePlate, @Make, @Model, @Year, @VIN, @CreatedAt)";

        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(sql, vehicle, cancellationToken: cancellationToken));
    }
}
