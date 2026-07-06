using RabbitMQ.Client;

namespace PerformanceDotNet.Messaging.Connection;

public interface IRabbitMqConnection : IAsyncDisposable
{
    IConnection Connection { get; }

    Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default);
}
