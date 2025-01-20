namespace Domain.Entities;

public class Phrase : BaseEntity
{
    public string Text { get; set; }

    public IEnumerable<TranslatedPhrase> TranslatedPhrases { get; set; }
}
