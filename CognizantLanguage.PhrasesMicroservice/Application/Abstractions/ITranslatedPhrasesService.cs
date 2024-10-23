using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface ITranslatedPhrasesService
{
    Task<Guid> CreateAsync(TranslatedPhraseIncomingDto incomingDto);
    Task<IEnumerable<TranslatedPhraseOutgoingDto>> GetAsync(TranslatedPhraseParams parameters);
    Task<TranslatedPhraseOutgoingDto> GetByIdAsync(Guid id);
    Task DeleteByIdAsync(Guid id);
}
