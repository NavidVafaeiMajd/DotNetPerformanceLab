namespace PerformanceDotNet.Messaging.Producer;

public interface IMessagePublisher
{
    Task PublishAsync<T>(
        string queueName,
        T message,
        CancellationToken cancellationToken = default
    );
}
