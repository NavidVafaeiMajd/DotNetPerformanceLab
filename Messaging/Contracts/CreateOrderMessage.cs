namespace PerformanceDotNet.Messaging.Contracts;

public sealed class CreateOrderMessage
{
    public int UserId { get; init; }

    public List<CreateOrderItemMessage> Items { get; init; } = [];
}

public sealed class CreateOrderItemMessage
{
    public int ProductId { get; init; }

    public int Quantity { get; init; }
}
