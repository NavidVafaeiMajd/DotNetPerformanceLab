using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerformanceDotNet.Messaging;
using PerformanceDotNet.Messaging.Contracts;
using PerformanceDotNet.Messaging.Producer;

public class CreateOrderDto
{
    public int UserId { get; set; }

    public List<CreateOrderItemDto> Items { get; set; } = [];
}

public class CreateOrderItemDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}

[ApiController]
[Route("api/order")]
public class OrderController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    private readonly IMessagePublisher _publisher;

    public OrderController(PerformanceDotNetContext db, IMessagePublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        page ??= 1;
        pageSize ??= 10;

        var offset = (page.Value - 1) * pageSize.Value;
        var orders = await _db
            .Orders.Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Skip(offset)
            .Take(pageSize.Value)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var message = new CreateOrderMessage
        {
            UserId = dto.UserId,
            Items = dto
                .Items.Select(x => new CreateOrderItemMessage
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                })
                .ToList(),
        };

        await _publisher.PublishAsync(QueueNames.Orders, message);

        return Accepted();
    }
}
