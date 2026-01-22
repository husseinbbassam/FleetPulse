using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using FleetPulse.Shared.Models;
using System.Text;
using System.Text.Json;

namespace FleetPulse.NotificationService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private const string QueueName = "notifications";

    public Worker(ILogger<Worker> logger, IConnection connection, IChannel channel)
    {
        _logger = logger;
        _connection = connection;
        _channel = channel;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _channel.QueueDeclareAsync(queue: QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        
        var consumer = new AsyncEventingBasicConsumer(_channel);
        
        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var notification = JsonSerializer.Deserialize<NotificationMessage>(message);
                
                if (notification != null)
                {
                    _logger.LogInformation(
                        "Processing notification {NotificationId} for vehicle {VehicleId}: {Message}",
                        notification.Id,
                        notification.VehicleId,
                        notification.Message);
                    
                    // Here you would implement actual notification logic:
                    // - Send email
                    // - Send SMS
                    // - Push notification
                    // - Webhook callback
                    
                    await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing notification");
                await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
            }
        };
        
        await _channel.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);
        
        _logger.LogInformation("NotificationService started consuming from RabbitMQ");
        
        // Keep the worker running
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
