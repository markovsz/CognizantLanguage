using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IMemorizedPhrasesService
{
    Task<Guid> CreateAsync(MemorizedPhraseIncomingDto incomingDto);
    Task<IEnumerable<MemorizedPhraseOutgoingDto>> GetAsync();
    Task<MemorizedPhraseOutgoingDto> GetByIdAsync(Guid id);
    Task DeleteByIdAsync(Guid id);
}
