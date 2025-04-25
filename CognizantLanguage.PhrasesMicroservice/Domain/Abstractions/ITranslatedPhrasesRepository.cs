using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface ITranslatedPhrasesRepository : IBaseRepository<TranslatedPhrase>
{
    Task<PaginatedListModel<TranslatedPhrase>> GetAsync(TranslatedPhraseParams parameters);
}
