namespace Infrastructure.Models.LibreTranslate;

public class TranslateIncomingDto
{
    public string q { get; set; }
    public string source { get; set; }
    public string target { get; set; }
    public string format { get; set; }
    public int alternatives { get; set; }
    public string api_key { get; set; }
}
