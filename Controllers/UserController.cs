using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly PerformanceDotNetContext _db;

    public UserController(PerformanceDotNetContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var users = await _db.Users.Include(p => p.Orders).ToArrayAsync();
        ;
        return Ok(users);
    }
}
