using RabbitMQ.Client;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ.Configuration;

public class RabbitMqConnection: IAsyncDisposable {
   private readonly IConnection _connection;
        public IChannel Channel { get; }  // Note: `IChannel` is the interface for channel in v7+ :contentReference[oaicite:2]{index=2}
        private readonly string _queueName;

        private RabbitMqConnection(IConnection connection, IChannel channel, string queueName) {
            _connection = connection;
            Channel = channel;
            _queueName = queueName;
        }
        public static async Task<RabbitMqConnection> CreateAsync(IConfiguration config, CancellationToken cancellationToken = default) {
            var factory = new ConnectionFactory {
                HostName = config["RabbitMQ:HostName"]!,
                UserName  = config["RabbitMQ:UserName"]!,
                Password  = config["RabbitMQ:Password"]!,
                VirtualHost = config["RabbitMQ:VirtualHost"] ?? "/"
            };
            var connection = await factory.CreateConnectionAsync(cancellationToken: cancellationToken);
            var channelOptions = new CreateChannelOptions(true, true, null);
            var channel = await connection.CreateChannelAsync(channelOptions, cancellationToken: cancellationToken);
            var queueName = config["RabbitMQ:QueueName"] ?? "default_queue";
            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
            return new RabbitMqConnection(connection, channel, queueName);
        }

        public async ValueTask DisposeAsync() {
            await Channel.CloseAsync();      
            await _connection.CloseAsync();   
            Channel.Dispose();
            _connection.Dispose();
        }
}