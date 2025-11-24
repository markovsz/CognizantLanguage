using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface ITranslatedPhrasesRepository : IBaseRepository<TranslatedPhrase>
{
    Task<TranslatedPhrase> GetByContentAsync(string content, bool trackChanges);
    Task<PaginatedListModel<TranslatedPhrase>> GetAsync(TranslatedPhraseParams parameters);
}
