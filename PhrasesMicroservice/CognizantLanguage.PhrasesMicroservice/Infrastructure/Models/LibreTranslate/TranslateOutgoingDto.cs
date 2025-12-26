namespace Infrastructure.Models.LibreTranslate;

public class TranslateOutgoingDto
{
    public IEnumerable<string> alternatives { get; set; }
    public DetectedLanguageOutgoingDto detectedLanguage { get; set; }
    public string translatedText { get; set; }
}
