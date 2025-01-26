using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.RequestParameters;

namespace Infrastructure.Extensions;

public static class RequestParamsHandlerExtensions
{
    public static IQueryable<MemorizedPhrase> FilterByParams(this IQueryable<MemorizedPhrase> entities, MemorizedPhraseParams parameters)
    {
        if (parameters.SourceLanguage is not null)
            entities = entities.Where(e => e.TranslatedPhrase.SourceLanguage.ShortName == parameters.SourceLanguage);

        if (parameters.TargetLanguage is not null)
            entities = entities.Where(e => e.TranslatedPhrase.TargetLanguage.ShortName == parameters.TargetLanguage);
        
        return entities;
    }

    public static IQueryable<TranslatedPhrase> FilterByParams(this IQueryable<TranslatedPhrase> entities, TranslatedPhraseParams parameters)
    {
        if (parameters.SourceLanguage is not null)
            entities = entities.Where(e => e.SourceLanguage.ShortName == parameters.SourceLanguage);

        if (parameters.TargetLanguage is not null)
            entities = entities.Where(e => e.TargetLanguage.ShortName == parameters.TargetLanguage);

        if (parameters.PhraseId is not null)
            entities = entities.Where(e => e.PhraseId == parameters.PhraseId);

        if (parameters.PhraseText is not null)
            entities = entities.Where(e => e.Phrase.Text == parameters.PhraseText);

        return entities;
    }

    public static IQueryable<Phrase> FilterByParams(this IQueryable<Phrase> entities, PhraseParams parameters)
    {
        if (parameters.Text is not null)
            entities = entities.Where(e => e.Text == parameters.Text);

        return entities;
    }
}
