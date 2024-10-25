namespace Application.DTOs.Outgoing;

public class MemorizedPhraseOutgoingDto
{
    public Guid Id { get; set; }
    public PhraseOutgoingDto Phrase { get; set; }
    public TranslatedPhraseOutgoingDto TranslatedPhrase;
    public string Stage { get; set; }
    public DateTime StageTimestamp { get; set; }
    public string Commentary { get; set; }
}
