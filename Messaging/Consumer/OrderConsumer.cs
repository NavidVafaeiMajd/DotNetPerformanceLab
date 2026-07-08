using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PerformanceDotNet.Messaging.Contracts;

namespace PerformanceDotNet.Messaging.Consumer;

public sealed class OrderConsumer
{
    private readonly PerformanceDotNetContext _db;

    public OrderConsumer(PerformanceDotNetContext db)
    {
        _db = db;
    }

    public async Task HandleAsync(ReadOnlyMemory<byte> body)
    {
        var message = JsonSerializer.Deserialize<CreateOrderMessage>(body.Span)!;

        var productIds = message.Items.Select(x => x.ProductId).ToList();

        var products = await _db.Products.Where(x => productIds.Contains(x.Id)).ToListAsync();

        var order = new Order { UserId = message.UserId, Status = OrderStatus.Pending };

        foreach (var item in message.Items)
        {
            var product = products.First(x => x.Id == item.ProductId);

            order.Items.Add(
                new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                }
            );
        }

        order.TotalPrice = order.Items.Sum(x => x.Quantity * x.UnitPrice);

        _db.Orders.Add(order);

        await _db.SaveChangesAsync();

        Console.WriteLine($"Order {order.Id} Saved");
    }
}
