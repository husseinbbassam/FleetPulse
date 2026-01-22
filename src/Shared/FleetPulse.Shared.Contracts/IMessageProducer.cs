namespace FleetPulse.Shared.Contracts;

public interface IMessageProducer<T>
{
    Task ProduceAsync(string topic, T message, CancellationToken cancellationToken = default);
}
