using Domain.Abstractions;
using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TranslatedPhrasesRepository : BaseRepository<TranslatedPhrase>, ITranslatedPhrasesRepository
{
	public TranslatedPhrasesRepository(RepositoryContext context)
		: base(context)
	{
	}

    public async Task<TranslatedPhrase> GetByContentAsync(string content, bool trackChanges)
    {
        return await GetByCondition(e => e.Phrase.Text.ToLower().Equals(content.ToLower()), trackChanges)
            .FirstOrDefaultAsync();
    }

    public async Task<PaginatedListModel<TranslatedPhrase>> GetAsync(TranslatedPhraseParams parameters)
    {
        var query = GetByCondition(e => true, false)
            .Include(e => e.Phrase)
            .Include(e => e.SourceLanguage)
            .Include(e => e.TargetLanguage)
            .Include(e => e.TranslationSource)
            .FilterByParams(parameters);

        var entities = await query
            .Pagination(parameters)
            .ToListAsync();


        var paginatedList = new PaginatedListModel<TranslatedPhrase>()
        {
            List = entities,
            Count = query.Count(),
            Page = parameters.Page.Value,
            PageSize = parameters.Size.Value
        };

        return paginatedList;
    }

    public async Task<IEnumerable<TranslatedPhrase>> GetSameAsync(TranslatedPhrase translatedPhrase) //??? what's for
    {
        return await GetByCondition(e => e.Equals(translatedPhrase), false)
            .ToListAsync();
    }
}
