public class Order : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public OrderStatus Status { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];
}
