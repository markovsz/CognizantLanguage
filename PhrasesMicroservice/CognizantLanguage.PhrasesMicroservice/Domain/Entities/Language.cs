namespace Domain.Entities;

public class Language : BaseEntity
{
    public string Name { get; set; }
    public string ShortName { get; set; }

    public IEnumerable<TranslatedPhrase> SourceTranslatedPhrases { get; set; }
    public IEnumerable<TranslatedPhrase> TargetTranslatedPhrases { get; set; }
}
