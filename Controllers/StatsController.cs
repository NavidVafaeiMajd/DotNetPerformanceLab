using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PerformanceDotNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    public StatsController(PerformanceDotNetContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = new
        {
            Products = await _db.Products.ToArrayAsync(),
        };

        return Ok(result);
    }
}
