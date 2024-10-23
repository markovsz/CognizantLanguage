namespace Application.DTOs.Incoming;

public class TranslatedPhraseIncomingDto
{
    public PhraseIncomingDto Phrase { get; set; }
    public string SourceLanguageShort { get; set; }
    public string TargetLanguageShort { get; set; }
    public string Translation { get; set; }
    public string TranslationSource { get; set; }
}
