using Domain.Abstractions;
using Domain.Entities;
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

	public async Task<IEnumerable<MemorizedPhrase>> GetAsync(MemorizedPhraseParams parameters)
	{
		return await GetByCondition(e => true, false)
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
            .FilterByParams(parameters)
			.ToListAsync();
	}
}
