using Domain.Entities;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IMemorizedPhrasesRepository : IBaseRepository<MemorizedPhrase>
{
    Task<IEnumerable<MemorizedPhrase>> GetAsync(MemorizedPhraseParams parameters);
}
