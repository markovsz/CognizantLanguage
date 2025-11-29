namespace Infrastructure.Models.GoogleTranslator;

public class TranslateIncomingDto
{
    public string source_lang { get; set; }
    public string target_lang { get; set; }
    public string text { get; set; }
}
