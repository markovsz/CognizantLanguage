namespace Domain.Entities;

public class MemorisationStatus : BaseEntity
{
    public string Name { get; set; }

    public IEnumerable<Phrase> Phrases { get; set; }
}
