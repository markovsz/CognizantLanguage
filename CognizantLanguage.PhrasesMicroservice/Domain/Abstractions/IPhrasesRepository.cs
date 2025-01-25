using Domain.Entities;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IPhrasesRepository : IBaseRepository<Phrase>
{
    Task<Phrase> GetCopyAsync(Phrase phrase);
    Task<IEnumerable<Phrase>> GetAsync(PhraseParams parameters);
}
