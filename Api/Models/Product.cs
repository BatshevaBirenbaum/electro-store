namespace Api.Models;

public class Product
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public required string Model { get; set; }
    public string? Specifications { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int Stock { get; set; }
}