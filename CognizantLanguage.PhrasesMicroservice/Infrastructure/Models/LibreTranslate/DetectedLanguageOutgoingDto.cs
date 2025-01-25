namespace Infrastructure.Models.LibreTranslate;

public class DetectedLanguageOutgoingDto
{
    public double confidence { get; set; }
    public string language { get; set; }
}
