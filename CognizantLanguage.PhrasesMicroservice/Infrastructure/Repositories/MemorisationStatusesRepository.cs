using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class MemorisationStatusesRepository : BaseRepository<MemorisationStatus>, IMemorisationStatusesRepository
{
    public MemorisationStatusesRepository(RepositoryContext context)
        : base(context)
    {
    }
}
