using System.Data;
using FleetPulse.Shared.Contracts;

namespace FleetPulse.Infrastructure.Repositories;

public abstract class BaseRepository
{
    protected readonly IDbConnectionFactory ConnectionFactory;

    protected BaseRepository(IDbConnectionFactory connectionFactory)
    {
        ConnectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    protected async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        return await ConnectionFactory.CreateConnectionAsync(cancellationToken);
    }
}
