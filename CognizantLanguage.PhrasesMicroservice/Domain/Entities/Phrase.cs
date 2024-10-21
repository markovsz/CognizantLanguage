namespace Domain.Entities;

public class Phrase : BaseEntity
{
    public string Text { get; set; }
    public string Translation { get; set; }

    public IEnumerable<TranslatedPhrase> TranslatedPhrases { get; set; }
}
