namespace HelloApi.DTOs;

public class OrderCreateDto
{
    public int PersonId { get; set; }
    public List<OrderCreateDetailDto> Details { get; set; } = [];
}

public class OrderCreateDetailDto
{
    public int ItemId { get; set; }
    public int Quantity { get; set; }
}

public class OrderReadDto
{
    public int Id { get; set; }
    public string PersonName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Total { get; set; }
    public List<OrderReadDetailDto> Details { get; set; } = [];
}

public class OrderReadDetailDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal LineTotal { get; set; }
}
