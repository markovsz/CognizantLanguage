namespace Application.DTOs.Outgoing;

public class TextTranslationOutgoingDto
{
    public string TranslatedText { get; set; }
    public LanguageOutgoingDto SourceLanguage { get; set; }
}
