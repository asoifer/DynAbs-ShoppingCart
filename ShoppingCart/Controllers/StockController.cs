using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Data;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers;

public record UpdateStockRequest(int? ProductId, string? ProductName, decimal? Price, int QuantityDelta);

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly ShoppingCartDbContext _db;

    public StockController(ShoppingCartDbContext db)
    {
        _db = db;
    }

    [HttpPut]
    public IActionResult UpdateStock([FromBody] UpdateStockRequest request)
    {
        var product = request.ProductId.HasValue
            ? _db.Products.Find(request.ProductId.Value)
            : _db.Products.FirstOrDefault(p => p.Name == request.ProductName);

        if (product == null)
        {
            if (string.IsNullOrWhiteSpace(request.ProductName) || request.Price == null)
                return BadRequest("New products require ProductName and Price.");

            product = new Product { Name = request.ProductName, Price = request.Price.Value };
            _db.Products.Add(product);
            _db.SaveChanges();

            _db.Stock.Add(new Stock { ProductId = product.Id, AvailableQuantity = 0 });
            _db.SaveChanges();
        }

        var stock = _db.Stock.FirstOrDefault(s => s.ProductId == product.Id)!;
        var updated = stock.AvailableQuantity + request.QuantityDelta;
        if (updated < 0)
            return BadRequest($"Cannot reduce stock below 0 (current: {stock.AvailableQuantity}).");

        stock.AvailableQuantity = updated;
        _db.SaveChanges();

        return Ok(new { product.Id, product.Name, stock.AvailableQuantity });
    }
}
