namespace Domain.Models;

public class PhrasePostMatch : BaseEntity
{
    public Guid Id { get; set; }
    public Guid PhraseId { get; set; }
    public Guid PostId { get; set; }
}
