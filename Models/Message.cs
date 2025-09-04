namespace HelloApi.Models;

public class Message
{
    public int Id { get; set; }
    public required string MessageText { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
