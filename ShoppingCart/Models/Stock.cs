namespace ShoppingCart.Models;

public class Stock
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int AvailableQuantity { get; set; }

    public Product Product { get; set; } = null!;
}
