using FleetPulse.NotificationService;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);

// Configure RabbitMQ Connection
var rabbitMqHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
var factory = new ConnectionFactory { HostName = rabbitMqHost };

builder.Services.AddSingleton(sp => factory.CreateConnectionAsync().GetAwaiter().GetResult());
builder.Services.AddSingleton(sp => 
{
    var connection = sp.GetRequiredService<IConnection>();
    return connection.CreateChannelAsync().GetAwaiter().GetResult();
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
