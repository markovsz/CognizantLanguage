using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities;

/**
 * It assumed to be several translations for one phrase
 * **/

public class TranslatedPhrase : BaseEntity
{
    public Guid PhraseId { get; set; }
    public Phrase Phrase { get; set; }

    public Guid SourceLanguageId { get; set; }
    public Language SourceLanguage { get; set; }

    public Guid TargetLanguageId { get; set; }
    public Language TargetLanguage { get; set; }

    public string Translation { get; set; }
    public Guid TranslationSourceId { get; set; }
    public TranslationSource TranslationSource { get; set; }

    //properties for custom translations, that cannot be publically visible

    public IEnumerable<MemorizedPhrase> MemorizedPhrases { get; set; }
    public IEnumerable<MemorizedPhrase> MemorizedContextPhrases { get; set; }


    public bool IsCustom()
    {
        return TranslationSource.Name == Enum.GetName(Enums.TranslationSource.Custom);
    }

    public override bool Equals(object obj)
    {
        var translatedPhrase = obj as TranslatedPhrase;
        return (PhraseId == translatedPhrase.PhraseId
                && SourceLanguageId == translatedPhrase.SourceLanguageId
                && TargetLanguageId == translatedPhrase.TargetLanguageId
                && TranslationSource == translatedPhrase.TranslationSource
                && Translation == translatedPhrase.Translation);
    }
}
