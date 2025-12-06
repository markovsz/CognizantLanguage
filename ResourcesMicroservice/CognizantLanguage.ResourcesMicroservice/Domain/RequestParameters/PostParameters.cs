namespace Domain.RequestParameters;

public class PostParameters : PaginationParameters
{
    public string? Content { get; set; }
    public string? ResourceName { get; set; }
    public Guid? PhraseId { get; set; }
    public Guid? UserId { get; set; }
}
