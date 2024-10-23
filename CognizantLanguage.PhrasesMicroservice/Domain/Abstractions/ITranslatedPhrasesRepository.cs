using Domain.Entities;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface ITranslatedPhrasesRepository : IBaseRepository<TranslatedPhrase>
{
    Task<IEnumerable<TranslatedPhrase>> GetAsync(TranslatedPhraseParams parameters);
}
