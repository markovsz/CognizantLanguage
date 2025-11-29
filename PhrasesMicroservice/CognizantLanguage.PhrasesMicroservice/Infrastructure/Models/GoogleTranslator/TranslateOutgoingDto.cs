namespace Infrastructure.Models.GoogleTranslator;

public class TranslateOutgoingDto
{
    public string status { get; set; }
    public string? translatedText { get; set; }
    public string? message { get; set; }
}
