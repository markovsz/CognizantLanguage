namespace Application.DTOs.Outgoing;

public class PostContentItemsOutgoingDto
{
    public IEnumerable<PostContentItemOutgoingDto> Items { get; set; }
    public string ResourceName { get; set; }
}
