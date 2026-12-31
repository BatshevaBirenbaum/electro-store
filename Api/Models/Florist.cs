namespace Api.Models;

public class Florist
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public string? Email { get; set; }
    public required string Address { get; set; }
    public List<Order> Orders { get; set; } = [];
}