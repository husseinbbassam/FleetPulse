using System.Data;

namespace FleetPulse.Shared.Contracts;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
