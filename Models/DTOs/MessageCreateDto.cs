// MessageCreateDto.cs
public class MessageCreateDto
{
    public string Message { get; set; } = string.Empty;
}

// MessageUpdateDto.cs
public class MessageUpdateDto
{
    public string Message { get; set; } = string.Empty;
}

// MessageReadDto.cs
public class MessageReadDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
