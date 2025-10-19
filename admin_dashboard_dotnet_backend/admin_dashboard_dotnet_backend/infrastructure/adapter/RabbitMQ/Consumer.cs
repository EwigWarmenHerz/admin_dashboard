using System.Text;
using admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ;

public class Consumer(RabbitMqConnection mq, IConfiguration config, ILogger<Consumer> logger)
    : BackgroundService {
    private readonly string _queueName = config["RabbitMQ:QueueName"]!;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        var channel = mq.Channel;
        await channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false);
            
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, args) => {
            try {
                var body = args.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                logger.LogInformation($"Received message: {message}");
                    //Do something with the data
                    
                    // Acknowledge message
                await channel.BasicAckAsync(
                        deliveryTag: args.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken);

                logger.LogInformation("Message processed successfully");
            }catch (Exception ex) {
                logger.LogError(ex, "❌ Error processing message");
                // optionally, use Nack or Reject
                await channel.BasicNackAsync(args.DeliveryTag, false, requeue: true);
            }
        };

        // Start consuming asynchronously
        await channel.BasicConsumeAsync(
            queue: _queueName,
            autoAck: false, // we’ll ack manually
            consumer: consumer,
            cancellationToken: stoppingToken);
        logger.LogInformation("🟢 RabbitMQ consumer started and listening...");
    }
}
