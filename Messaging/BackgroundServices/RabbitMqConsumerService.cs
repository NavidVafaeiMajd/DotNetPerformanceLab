using PerformanceDotNet.Messaging.Connection;
using PerformanceDotNet.Messaging.Consumer;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PerformanceDotNet.Messaging.BackgroundServices;

public sealed class RabbitMqConsumerService : BackgroundService
{
    private readonly IRabbitMqConnection _connection;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMqConsumerService(
        IRabbitMqConnection connection,
        IServiceScopeFactory scopeFactory
    )
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var channel = await _connection.CreateChannelAsync(stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueNames.Orders,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 100                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              add,
            global: false,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var consumer = scope.ServiceProvider.GetRequiredService<OrderConsumer>();

                await consumer.HandleAsync(ea.Body);

                await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);

                Console.WriteLine("ACK");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await channel.BasicNackAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    requeue: true,
                    cancellationToken: stoppingToken
                );

                Console.WriteLine("NACK");
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueNames.Orders,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
