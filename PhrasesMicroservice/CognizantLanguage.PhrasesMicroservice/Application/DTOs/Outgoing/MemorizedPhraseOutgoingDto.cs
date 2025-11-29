namespace Application.DTOs.Outgoing;

public class MemorizedPhraseOutgoingDto
{
    public Guid Id { get; set; }
    public TranslatedPhraseOutgoingDto TranslatedPhrase { get; set; }
    public TranslatedPhraseOutgoingDto TranslatedContextPhrase { get; set; }
    public string Stage { get; set; }
    public DateTime StageTimestamp { get; set; }
    public Guid UserId { get; set; }
    public string Commentary { get; set; }
    public string State { get; set; }
    public int HoursUntilExpired { get; set; }
    public uint PhraseOffset { get; set; }
}
