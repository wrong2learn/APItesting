namespace CrudTest.Infrastructure.Persistence.Entities;

public partial class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public int OrderStatusId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual OrderStatus OrderStatus { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
