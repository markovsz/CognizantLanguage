using Domain.Enums;

namespace Domain.RequestParameters;

public class MemorizedPhraseParams : PaginationParams
{
    public string? State { get; set; }
    public string? SourceLanguage { get; set; }
    public string? TargetLanguage { get; set; }
    public Guid? UserId { get; set; }
}
