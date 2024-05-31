using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class PhraseTypesRepository : BaseRepository<PhraseType>, IPhraseTypesRepository
{
    public PhraseTypesRepository(RepositoryContext context)
        : base(context)
    {
    }
}
