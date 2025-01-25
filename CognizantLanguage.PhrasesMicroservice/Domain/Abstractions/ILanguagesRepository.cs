using Domain.Entities;

namespace Domain.Abstractions;

public interface ILanguagesRepository : IBaseRepository<Language>
{
    Task<Language> GetByNameAsync(string name, bool trackChanges);
    Task<Language> GetByShortNameAsync(string shortName, bool trackChanges);
}
