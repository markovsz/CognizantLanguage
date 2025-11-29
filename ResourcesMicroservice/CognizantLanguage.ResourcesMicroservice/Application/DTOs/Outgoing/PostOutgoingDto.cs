namespace Application.DTOs.Outgoing;

public class PostOutgoingDto
{
    public Guid Id { get; set; }
    public string Content { get; set; }
    public string SourceUrl { get; set; }
    public ResourceOutgoingDto Resource { get; set; }
}
