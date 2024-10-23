using Domain.Abstractions;
using Domain.Entities;
using Domain.RequestParameters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TranslatedPhrasesRepository : BaseRepository<TranslatedPhrase>, ITranslatedPhrasesRepository
{
	public TranslatedPhrasesRepository(RepositoryContext context)
		: base(context)
	{
	}

    public async Task<IEnumerable<TranslatedPhrase>> GetAsync(TranslatedPhraseParams parameters)
    {
        return await GetByCondition(e => true, false)
            .ToListAsync();
    }

    public async Task<IEnumerable<TranslatedPhrase>> GetSameAsync(TranslatedPhrase translatedPhrase)
    {
        return await GetByCondition(e => true, false)
            .Where(e => e.Equals(translatedPhrase))
            .ToListAsync();
    }
}
