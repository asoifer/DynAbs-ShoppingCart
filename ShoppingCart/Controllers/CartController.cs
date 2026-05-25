using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Extensions;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public CartController(ShoppingCartDbContext db)
    {
        _db = db;
    }

    [HttpPost("add")]
    public IActionResult AddToCart(int userId, int productId, int quantity)
    {
        var user = _db.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return NotFound($"User {userId} not found.");

        var product = _db.Products.Find(productId);
        if (product == null)
            return NotFound($"Product {productId} not found.");

        var available = _db.Stock.GetAvailable(product);
        if (available < quantity)
            return BadRequest($"Only {available} units available.");

        var entry = _db.CartEntries.FirstOrDefault(
            e => e.UserId == userId && e.ProductId == productId);

        if (entry == null)
        {
            entry = new CartEntry { UserId = userId, ProductId = productId, Quantity = 0 };
            _db.CartEntries.Add(entry);
        }

        entry.Quantity += quantity;   // slicing criterion
        _db.SaveChanges();

        return Ok(new { entry.Id, entry.UserId, entry.ProductId, entry.Quantity });
    }

    [HttpGet("{userId}")]
    public IActionResult GetCart(int userId)
    {
        var user = _db.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return NotFound($"User {userId} not found.");

        var entries = _db.CartEntries
            .Where(e => e.UserId == userId)
            .Select(e => new
            {
                e.Id,
                e.ProductId,
                ProductName = e.Product.Name,
                Price = e.Product.Price,
                e.Quantity,
                Total = e.Product.Price * e.Quantity
            })
            .ToList();

        return Ok(new { UserId = userId, UserName = user.Name, Items = entries });
    }
}
