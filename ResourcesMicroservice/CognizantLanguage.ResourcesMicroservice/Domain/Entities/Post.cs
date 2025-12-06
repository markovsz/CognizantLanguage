namespace Domain.Entities;

public class Post : BaseEntity
{
    public string SourceUrl { get; set; }
    public Guid ResourceId { get; set; }
    public string Content { get; set; }
    public Guid UserId { get; set; }
}
