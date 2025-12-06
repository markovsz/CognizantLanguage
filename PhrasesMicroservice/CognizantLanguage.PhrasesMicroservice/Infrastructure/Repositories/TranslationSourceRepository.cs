using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TranslationSourceRepository : BaseRepository<TranslationSource>, ITranslationSourceRepository
{
    public TranslationSourceRepository(RepositoryContext context)
        : base(context)
    {
    }

    public async Task<TranslationSource> GetByNameAsync(string name)
    {
        return await GetByCondition(e => e.Name == name, false)
        .FirstOrDefaultAsync();
    }
}
