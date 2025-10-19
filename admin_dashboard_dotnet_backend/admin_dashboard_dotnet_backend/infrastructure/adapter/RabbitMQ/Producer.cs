using System.Text;
using admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ.Configuration;
using RabbitMQ.Client;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ;

public class Producer {
    private readonly RabbitMqConnection _mq;
    private readonly ILogger<Producer> _logger;
    private readonly string _queueName;

    public Producer(RabbitMqConnection mq, IConfiguration config, ILogger<Producer> logger) {
        _mq = mq;
        _logger = logger;
        _queueName = config["RabbitMQ:QueueName"]!;
    }

    public async Task PublishUserEventAsync(string eventMessage, CancellationToken cancellationToken = default) {
        try {
            var channel = _mq.Channel;
            await channel.QueueDeclareAsync(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
            var body = Encoding.UTF8.GetBytes(eventMessage);

            
            var props = new BasicProperties {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent
            };
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _queueName,
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: cancellationToken
            );

            _logger.LogInformation("Sent message to queue '{Queue}': {Message}", _queueName, eventMessage);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "❌ Failed to publish message");
            throw;
        }
    }
}