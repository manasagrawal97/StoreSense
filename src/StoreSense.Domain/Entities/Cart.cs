namespace StoreSense.Domain.Entities;

public class Cart
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime UpdatedAtUtc { get; set; }
    public List<CartItem> Items { get; set; } = new();
}