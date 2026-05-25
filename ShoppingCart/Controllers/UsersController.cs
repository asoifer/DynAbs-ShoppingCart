using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

public record CreateUserRequest(string Name);

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public UsersController(ShoppingCartDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var user = new User { Name = request.Name };
        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(new { user.Id, user.Name });
    }

    [HttpDelete("{userId}")]
    public IActionResult DeleteUser(int userId)
    {
        var user = _db.Users.Find(userId);
        if (user == null)
            return NotFound($"User {userId} not found.");

        _db.Users.Remove(user);
        _db.SaveChanges();

        return NoContent();
    }
}
