using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    private readonly IMemoryCache _cache;

    public UserController(PerformanceDotNetContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var users = await _cache.GetOrCreateAsync(
            "users",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

                return await _db.Users.AsNoTracking().Include(u => u.Orders).ToArrayAsync();
            }
        );

        return Ok(users);
    }
}
