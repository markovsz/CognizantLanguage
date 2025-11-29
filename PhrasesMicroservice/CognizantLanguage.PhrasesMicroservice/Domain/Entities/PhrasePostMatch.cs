namespace Domain.Entities;

public class PhrasePostMatch : BaseEntity
{
    public Guid PhraseId { get; set; }
    public Phrase Phrase { get; set; }
    public Guid PostId { get; set; }
}
