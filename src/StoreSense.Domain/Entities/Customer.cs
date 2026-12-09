namespace StoreSense.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public Cart? Cart { get; set; }
    public List<Order> Orders { get; set; } = new();
}