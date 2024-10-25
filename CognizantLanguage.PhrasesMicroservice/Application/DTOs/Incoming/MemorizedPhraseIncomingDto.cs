namespace Application.DTOs.Incoming;

public class MemorizedPhraseIncomingDto
{
    public TranslatedPhraseIncomingDto Phrase { get; set; }
    public TranslatedPhraseIncomingDto Context { get; set; }
    public string Commentary { get; set; }
}
