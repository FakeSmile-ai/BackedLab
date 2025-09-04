namespace HelloApi.Models;

public class Person
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public string? Email { get; set; }

    public List<Order> Orders { get; set; } = [];
}
