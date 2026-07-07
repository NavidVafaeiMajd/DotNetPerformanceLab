using System.Text;

namespace PerformanceDotNet.Messaging.Consumer;

public sealed class OrderConsumer
{
    public Task HandleAsync(ReadOnlyMemory<byte> body)
    {
        var json = Encoding.UTF8.GetString(body.Span);

        Console.WriteLine("================================");
        Console.WriteLine("Message Received");
        Console.WriteLine(json);
        Console.WriteLine("================================");

        return Task.CompletedTask;
    }
}