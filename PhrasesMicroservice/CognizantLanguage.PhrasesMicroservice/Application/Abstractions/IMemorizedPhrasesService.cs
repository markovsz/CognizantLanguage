using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IMemorizedPhrasesService
{
    Task<Guid> CreateAsync(MemorizedPhraseIncomingDto incomingDto, Guid userId);
    Task<MemorizedPhrasesListOutgoingDto> GetAsync(MemorizedPhraseParams parameters);
    Task<MemorizedPhraseOutgoingDto> GetByIdAsync(Guid id, Guid userId);
    Task SetNewPhraseStageAsync(Guid id, Guid userId);
    Task DeleteByIdAsync(Guid id, Guid userId);
}
