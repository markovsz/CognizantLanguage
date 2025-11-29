namespace Application.DTOs.Incoming;

public class TextTranslationIncomingDto
{
    public string Text { get; set; }
    public string SourceLanguage { get; set; }
    public string TargetLanguage { get; set; }
    public string TranslationSource { get; set; }
}
