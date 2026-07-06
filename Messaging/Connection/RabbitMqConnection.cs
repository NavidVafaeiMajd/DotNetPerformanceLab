using Microsoft.Extensions.Options;
using PerformanceDotNet.Messaging.Configuration;
using RabbitMQ.Client;

namespace PerformanceDotNet.Messaging.Connection;

public sealed class RabbitMqConnection : IRabbitMqConnection
{
    private readonly IConnection _connection;

    public RabbitMqConnection(IOptions<RabbitMqOptions> options)
    {
        var rabbitOptions = options.Value;

        var factory = new ConnectionFactory
        {
            HostName = rabbitOptions.Host,
            Port = rabbitOptions.Port,
            UserName = rabbitOptions.Username,
            Password = rabbitOptions.Password,
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
    }

    public IConnection Connection => _connection;

    public Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        return _connection.CreateChannelAsync(cancellationToken: cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection.IsOpen)
            await _connection.CloseAsync();

        await _connection.DisposeAsync();
    }
}
