namespace Application.DTOs.Outgoing;

public class PhraseOutgoingDto
{
    public Guid Id { get; set; }
    public string Text { get; set; }
    public string Translation { get; set; }
    public PhraseTypeOutgoingDto PhraseType { get; set; }
    public MemorisationStatusOutgoingDto MemorisationStatus { get; set; }
}
