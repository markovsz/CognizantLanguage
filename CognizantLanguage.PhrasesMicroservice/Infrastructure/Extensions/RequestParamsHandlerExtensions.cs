using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.RequestParameters;

namespace Infrastructure.Extensions;

public static class RequestParamsHandlerExtensions
{
    public static IQueryable<MemorizedPhrase> FilterByParams(this IQueryable<MemorizedPhrase> entities, MemorizedPhraseParams parameters)
    {
        if (parameters.State is not null)
        {
            MemorizedPhraseState state;
            if (!Enum.TryParse(parameters.State, true, out state))
                throw new BadRequestException("state is invalid");
            var ex = DomainExtensions.ComparePhraseStateExpLambda(state);
            entities = entities.Where(ex);
        }

        if (parameters.SourceLanguage is not null)
            entities = entities.Where(e => e.TranslatedPhrase.SourceLanguage.ShortName == parameters.SourceLanguage);

        if (parameters.TargetLanguage is not null)
            entities = entities.Where(e => e.TranslatedPhrase.TargetLanguage.ShortName == parameters.TargetLanguage);
        
        if (parameters.UserId is not null)
            entities = entities.Where(e => e.UserId == parameters.UserId);
        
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

    public static IQueryable<T> Pagination<T>(this IQueryable<T> entities, PaginationParams parameters)
    {
        if (parameters.Page is null || parameters.Page < 1 || 
            parameters.Size is null || parameters.Size < 1)
            throw new BadRequestException("pagination parameters are invalid");

        entities = entities.Skip((parameters.Page.Value - 1) * parameters.Size.Value);
        entities = entities.Take(parameters.Size.Value);

        return entities;
    }

    public static int PagesCount<T>(this IQueryable<T> entities, PaginationParams parameters)
    {
        int pagesCount = (entities.Count() - 1) / parameters.Size.Value;

        return pagesCount;
    }
}
