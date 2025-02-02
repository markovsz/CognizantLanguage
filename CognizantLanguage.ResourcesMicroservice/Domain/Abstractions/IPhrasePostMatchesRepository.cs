using Domain.Entities;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IPhrasePostMatchesRepository
{
    Task CreateAsync(PhrasePostMatch entity);
    Task<PhrasePostMatch> GetByIdAsync(Guid id);
    Task<IEnumerable<PhrasePostMatch>> GetMatchesAsync(PhrasePostMatchParameters requestParams);
    Task DeleteByIdAsync(Guid id);
}
