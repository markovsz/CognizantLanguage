using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LanguagesRepository : BaseRepository<Language>, ILanguagesRepository
{
    public LanguagesRepository(RepositoryContext context)
        : base(context)
    {
    }

    public async Task<Language> GetByNameAsync(string name, bool trackChanges) =>
        await GetByCondition(e => e.Name.Equals(name), trackChanges)
        .FirstOrDefaultAsync();

    public async Task<Language> GetByShortNameAsync(string shortName, bool trackChanges) =>
        await GetByCondition(e => e.ShortName.Equals(shortName), trackChanges)
        .FirstOrDefaultAsync();
}
