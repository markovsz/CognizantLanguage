using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PhrasesRepository : BaseRepository<Phrase>, IPhrasesRepository
{
    public PhrasesRepository(RepositoryContext context)
        : base(context)
    {
    }

    public async override Task<Phrase> GetByIdAsync(Guid id, bool trackChanges) =>
        await GetByCondition(e => true, false)
        .Include(e => e.PhraseType)
        .Include(e => e.MemorisationStatus)
        .FirstOrDefaultAsync();

    public async override Task<IEnumerable<Phrase>> GetAsync() =>
        await GetByCondition(e => true, false)
        .Include(e => e.PhraseType)
        .Include(e => e.MemorisationStatus)
        .ToListAsync();
}
