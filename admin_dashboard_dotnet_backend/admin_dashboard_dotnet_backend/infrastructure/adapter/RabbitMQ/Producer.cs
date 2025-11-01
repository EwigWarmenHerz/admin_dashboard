using System.Text;
using System.Threading.Channels;
using admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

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

    public async Task<string> PublishCallAsync(string eventMessage, CancellationToken cancellationToken = default) {
        try {
            var channel = _mq.Channel;
            var replyQueue = await channel.QueueDeclareAsync(
                queue: "",
                durable: false,
                exclusive: true,
                autoDelete: true,
                arguments: null,
                cancellationToken: cancellationToken
            );
            var correlationId = Guid.NewGuid().ToString();
            var body = Encoding.UTF8.GetBytes(eventMessage);
            var props = new BasicProperties {
                ContentType = "application/json",
                CorrelationId = correlationId,
                ReplyTo = replyQueue.QueueName
            };
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _queueName,
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: cancellationToken
            );
            var taskCompletionSource = new TaskCompletionSource<object>();
            _logger.LogInformation("Sent message to queue '{Queue}': {Message}", _queueName, eventMessage);
            var consumer = new AsyncEventingBasicConsumer(channel);
            Receiver(cancellationToken, consumer, correlationId, taskCompletionSource, channel);
            await channel.BasicConsumeAsync(
                queue: replyQueue.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: cancellationToken
            );

            return (string) await taskCompletionSource.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);

        }
        catch (Exception ex) {
            _logger.LogError(ex, "❌ Failed to publish message");
            throw;
        }
    }

    private void Receiver(CancellationToken cancellationToken, AsyncEventingBasicConsumer consumer,
        string correlationId, TaskCompletionSource<object> taskCompletionSource, IChannel channel) {
        consumer.ReceivedAsync += async (events, args) => {
            if (args.BasicProperties.CorrelationId == correlationId) {
                var response = Encoding.UTF8.GetString(args.Body.ToArray());
                Console.WriteLine("ojojojojojojojo");
                _logger.LogInformation("Received message: {Response}", response);
                taskCompletionSource.TrySetResult(response);
            }
            await channel.BasicAckAsync(
                args.DeliveryTag,
                multiple: false, 
                cancellationToken: cancellationToken);
        };
    }
}