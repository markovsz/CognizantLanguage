using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class PhrasesRepository : BaseRepository<Phrase>, IPhrasesRepository
{
    public PhrasesRepository(RepositoryContext context)
        : base(context)
    {
    }
}
