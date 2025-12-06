using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class PhrasePostMatchesRepository : BaseRepository<PhrasePostMatch>, IPhrasePostMatchesRepository
{
    public PhrasePostMatchesRepository(RepositoryContext context)
        : base(context)
    {
    }
}
