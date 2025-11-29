using Domain.Abstractions;
using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MemorizedPhrasesRepository : BaseRepository<MemorizedPhrase>, IMemorizedPhrasesRepository
{
	public MemorizedPhrasesRepository(RepositoryContext context)
		: base(context)
	{
	}

	public async Task<MemorizedPhrase> GetByUserAndTranslatedIdAsync(Guid translatedPhraseId, Guid userId, bool trackChanges)
	{
		return await GetByCondition(e => 
			e.UserId == userId &&
			e.TranslatedContextPhraseId == translatedPhraseId, trackChanges)?
			.FirstOrDefaultAsync();
	}

	public async Task<PaginatedListModel<MemorizedPhrase>> GetAsync(MemorizedPhraseParams parameters)
	{

		var query = GetByCondition(e => true, false)
			.Include(e => e.TranslatedPhrase)
			.Include(e => e.TranslatedPhrase)
				.ThenInclude(e => e.Phrase)
			.Include(e => e.TranslatedPhrase)
				.ThenInclude(e => e.SourceLanguage)
			.Include(e => e.TranslatedPhrase)
				.ThenInclude(e => e.TargetLanguage)
			.Include(e => e.TranslatedPhrase)
				.ThenInclude(e => e.TranslationSource)
			.Include(e => e.TranslatedContextPhrase)
			.Include(e => e.TranslatedContextPhrase)
				.ThenInclude(e => e.Phrase)
			.Include(e => e.TranslatedContextPhrase)
				.ThenInclude(e => e.SourceLanguage)
			.Include(e => e.TranslatedContextPhrase)
				.ThenInclude(e => e.TargetLanguage)
			.Include(e => e.TranslatedContextPhrase)
				.ThenInclude(e => e.TranslationSource)
			.FilterByParams(parameters);

		var entities = await query
            .Pagination(parameters)
            .ToListAsync();


		var paginatedList = new PaginatedListModel<MemorizedPhrase>()
		{
			List = entities,
			Count = query.Count(),
			Page = parameters.Page.Value,
			PageSize = parameters.Size.Value
		};

		return paginatedList;
	}
}
