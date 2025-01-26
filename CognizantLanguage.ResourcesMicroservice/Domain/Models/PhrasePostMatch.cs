namespace Domain.Models;

public class PhrasePostMatch : BaseEntity
{
    public Guid PhraseId { get; set; }
    public Guid PostId { get; set; }
}
