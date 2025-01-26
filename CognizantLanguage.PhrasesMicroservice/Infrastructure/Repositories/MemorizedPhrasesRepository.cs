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
            .FilterByParams(parameters)
			.ToListAsync();
	}
}
