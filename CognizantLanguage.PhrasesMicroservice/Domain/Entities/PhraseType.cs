namespace Domain.Entities;

public class PhraseType : BaseEntity
{
    public string Name { get; set; }

    public IEnumerable<Phrase> Phrases { get; set; }
}
