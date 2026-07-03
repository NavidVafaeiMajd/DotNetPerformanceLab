using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

    public OrderController(PerformanceDotNetContext db)
    {
        _db = db;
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
        var productId = dto.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products.Where(p => productId.Contains(p.Id)).ToListAsync();

        var order = new Order { UserId = dto.UserId, Status = OrderStatus.Pending };
        foreach (var item in dto.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);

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

        return Ok(order.Id);
    }
}
