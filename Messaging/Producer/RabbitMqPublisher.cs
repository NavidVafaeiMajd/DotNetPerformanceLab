using System.Text;
using System.Text.Json;
using PerformanceDotNet.Messaging.Connection;
using RabbitMQ.Client;

namespace PerformanceDotNet.Messaging.Producer;

public sealed class RabbitMqPublisher : IMessagePublisher
{
    private readonly IRabbitMqConnection _connection;

    public RabbitMqPublisher(IRabbitMqConnection connection)
    {
        _connection = connection;
    }

    public async Task PublishAsync<T>(
        string queueName,
        T message,
        CancellationToken cancellationToken = default
    )
    {
        await using var channel = await _connection.CreateChannelAsync(cancellationToken);

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken
        );

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: queueName,
            mandatory: false,
            body: body,
            cancellationToken: cancellationToken
        );
    }
}
