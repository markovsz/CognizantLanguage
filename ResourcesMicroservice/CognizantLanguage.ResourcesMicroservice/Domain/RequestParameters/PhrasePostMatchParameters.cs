namespace Domain.RequestParameters;

public class PhrasePostMatchParameters : PaginationParameters
{
    public Guid? PostId { get; set; }
    public Guid? PhraseId { get; set; }
    public string? PhraseText { get; set; }
}
