namespace Domain.Models;

public class ViewPostModel
{

    public Guid Id { get; set; }
    public string Content { get; set; }
    public string SourceUrl { get; set; }
    public Guid ResourceId { get; set; }
    public string ResourceName { get; set; }
    public Guid UserId { get; set; }
}
