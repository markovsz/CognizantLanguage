namespace Domain.Models;

public class Post
{
    public Guid Id { get; set; }
    public string SourceUrl { get; set; }
    public Guid ResourceId { get; set; }
    public string Content { get; set; }
}
