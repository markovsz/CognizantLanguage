namespace Application.DTOs.Incoming;

public class MemorizedPhraseIncomingDto
{
    public Guid? TranslatedPhraseId { get; set; }
    public TranslatedPhraseIncomingDto TranslatedPhrase { get; set; }
    public Guid? TranslatedContextPhraseId { get; set; }
    public TranslatedPhraseIncomingDto TranslatedContextPhrase { get; set; }
    public string Commentary { get; set; }
}
