using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace FleetPulse.Infrastructure.Messaging;

public class RabbitMQPublisher<T> : IDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public RabbitMQPublisher(string hostName, string queueName)
    {
        var factory = new ConnectionFactory { HostName = hostName };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        
        _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false).GetAwaiter().GetResult();
    }

    public async Task PublishAsync(string queueName, T message, CancellationToken cancellationToken = default)
    {
        var messageJson = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(messageJson);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await _channel.BasicPublishAsync(exchange: string.Empty, routingKey: queueName, mandatory: false, basicProperties: properties, body: body, cancellationToken: cancellationToken);
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
