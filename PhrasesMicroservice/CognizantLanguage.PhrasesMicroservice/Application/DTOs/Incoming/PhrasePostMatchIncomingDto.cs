namespace Application.DTOs.Incoming;

public class PhrasePostMatchIncomingDto
{
    public Guid Id { get; set; }
    public Guid PhraseId { get; set; }
    public Guid PostId { get; set; }
}
