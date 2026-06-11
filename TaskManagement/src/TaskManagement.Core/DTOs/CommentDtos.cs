namespace TaskManagement.Core.DTOs;

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int TaskId { get; set; }
    public string? TaskTitle { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateCommentDto
{
    public string Content { get; set; } = string.Empty;
    public int TaskId { get; set; }
}

public class UpdateCommentDto
{
    public string Content { get; set; } = string.Empty;
}
