namespace Domain.RequestParameters;

public class PostParameters : PaginationParameters
{
    public string? PhraseText { get; set; }
    public string? ResourceName { get; set; }
    public Guid? PhraseId { get; set; }
}
