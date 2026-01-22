using Confluent.Kafka;
using FleetPulse.Shared.Contracts;
using System.Text.Json;

namespace FleetPulse.Infrastructure.Messaging;

public class KafkaProducer<T> : IMessageProducer<T>, IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer(ProducerConfig config)
    {
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task ProduceAsync(string topic, T message, CancellationToken cancellationToken = default)
    {
        var messageJson = JsonSerializer.Serialize(message);
        var kafkaMessage = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString(),
            Value = messageJson
        };

        await _producer.ProduceAsync(topic, kafkaMessage, cancellationToken);
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}
