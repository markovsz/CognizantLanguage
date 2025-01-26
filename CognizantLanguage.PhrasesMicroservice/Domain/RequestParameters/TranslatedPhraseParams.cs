namespace Domain.RequestParameters;

public class TranslatedPhraseParams
{
    public string? SourceLanguage { get; set; }
    public string? TargetLanguage { get; set; }
    public Guid? PhraseId { get; set; }
    public string? PhraseText { get; set; }
}
