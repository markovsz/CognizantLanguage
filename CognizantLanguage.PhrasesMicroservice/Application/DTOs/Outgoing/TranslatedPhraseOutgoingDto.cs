namespace Application.DTOs.Outgoing;

public class TranslatedPhraseOutgoingDto
{
    public Guid Id { get; set; }
    public PhraseOutgoingDto Phrase { get; set; }
    public LanguageOutgoingDto SourceLanguage { get; set; }
    public LanguageOutgoingDto TargetLanguage { get; set; }
    public string Translation { get; set; }
    public TranslationSourceOutgoingDto TranslationSource { get; set; }
}
