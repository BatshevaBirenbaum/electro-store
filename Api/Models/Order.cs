namespace Api.Models;

public enum OrderStatus { New, Delivered, Cancelled }

public class Order
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int FloristId { get; set; }
    public Florist? Florist { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateOnly? DeliveryDate { get; set; }
    public bool IsPaid { get; set; }
    public string? PaymentMethod { get; set; }
    public decimal SalePrice { get; set; }
    public decimal RewardAmount { get; set; } = 20;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public DateOnly? RewardPaidDate { get; set; }
    public string? Notes { get; set; }
}