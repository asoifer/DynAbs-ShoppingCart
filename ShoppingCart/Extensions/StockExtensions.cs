using Microsoft.EntityFrameworkCore;
using ShoppingCart.Models;

namespace ShoppingCart.Extensions;

public static class StockExtensions
{
    public static int GetAvailable(this DbSet<Stock> stock, Product product)
        => stock.FirstOrDefault(s => s.ProductId == product.Id)?.AvailableQuantity ?? 0;
}
