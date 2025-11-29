namespace Domain.RequestParameters;

public class TranslatedPhraseParams : PaginationParams
{
    public string? SourceLanguage { get; set; }
    public string? TargetLanguage { get; set; }
    public Guid? PhraseId { get; set; }
    public string? PhraseText { get; set; }
}
