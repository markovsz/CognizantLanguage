using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IMemorizedPhrasesRepository : IBaseRepository<MemorizedPhrase>
{
    Task<PaginatedListModel<MemorizedPhrase>> GetAsync(MemorizedPhraseParams parameters);
}
