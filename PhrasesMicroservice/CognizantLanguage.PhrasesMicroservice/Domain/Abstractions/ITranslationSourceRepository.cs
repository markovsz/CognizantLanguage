using Domain.Entities;

namespace Domain.Abstractions;

public interface ITranslationSourceRepository : IBaseRepository<TranslationSource>
{
    Task<TranslationSource> GetByNameAsync(string name);
}
