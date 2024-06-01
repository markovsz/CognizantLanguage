using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IPhrasesService
{
    Task<Guid> CreateAsync(PhraseIncomingDto incomingDto);
    Task<PhraseOutgoingDto> GetByIdAsync(Guid id);
    Task<IEnumerable<PhraseOutgoingDto>> GetAsync();
    Task UpdateAsync(Guid id, PhraseUpdateDto incomingDto);
    Task DeleteByIdAsync(Guid id);
}
