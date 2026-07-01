using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    private readonly IDistributedCache _cache;

    public UserController(PerformanceDotNetContext db, IDistributedCache cache)
    {
        _db = db;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        const string cacheKey = "users";

        var cachedUsers = await _cache.GetStringAsync(cacheKey);

        if (cachedUsers is not null)
        {
            var users = JsonSerializer.Deserialize<User[]>(cachedUsers);

            return Ok(users);
        }
        var dbUsers = await _db
            .Users.Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                Orders = u.Orders.Select(o => new { o.Id, o.CreatedAt }),
            })
            .ToArrayAsync();
        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(dbUsers),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            }
        );

        return Ok(dbUsers);
    }
}
