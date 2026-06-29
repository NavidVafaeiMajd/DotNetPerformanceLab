using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PerformanceDotNet.Controllers;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }

    public decimal Price { get; set; }

    public string CategoryName { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    public ProductController(PerformanceDotNetContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var offset = (page - 1) * pageSize;

        var result = new
        {
            // Products = await _db
            //     .Products.Include(p => p.Category)
            //     .OrderBy(p => p.Id)
            //     .Skip((page - 1) * pageSize)
            //     .Take(pageSize)
            //     .Select(p => new
            //     {
            //         p.Id,
            //         p.Name,
            //         p.Price,
            //         p.Stock,
            //         CategoryName = p.Category.Name,
            //     })
            //     .ToArrayAsync(),

            Products = await _db
                .Database.SqlQueryRaw<ProductDto>(
                    """
                    SELECT
                        p.Id,
                        p.Name,
                        p.Price,
                        c.Name AS CategoryName
                    FROM Products p
                    INNER JOIN Categories c ON p.CategoryId = c.Id
                    ORDER BY p.Id
                    OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY
                    """,
                    offset,
                    pageSize
                )
                .ToArrayAsync(),
        };

        return Ok(result);
    }
}
