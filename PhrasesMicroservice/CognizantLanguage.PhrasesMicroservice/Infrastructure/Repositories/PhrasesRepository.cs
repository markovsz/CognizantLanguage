using Domain.Abstractions;
using Domain.Entities;
using Domain.RequestParameters;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PhrasesRepository : BaseRepository<Phrase>, IPhrasesRepository
{
    public PhrasesRepository(RepositoryContext context)
        : base(context)
    {
    }

    public async Task<Phrase> GetCopyAsync(Phrase phrase)
    {
        return await GetByCondition(e => e.Equals(phrase), false)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Phrase>> GetAsync(PhraseParams parameters)
    {
        return await GetByCondition(e => true, false)
            .FilterByParams(parameters)
            .ToListAsync();
    }
}
