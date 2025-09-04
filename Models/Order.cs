using System.ComponentModel.DataAnnotations.Schema;

namespace HelloApi.Models;

public class Order
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public List<OrderDetail> Details { get; set; } = [];
}
