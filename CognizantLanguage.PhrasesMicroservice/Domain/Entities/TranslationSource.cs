namespace Domain.Entities;

public class TranslationSource : BaseEntity
{
    public string Name { get; set; }

    public IEnumerable<TranslatedPhrase> TranslatedPhrases { get; set; }
}
