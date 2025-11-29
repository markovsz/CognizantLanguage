using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IPhrasePostMatchesService
{
    Task<Guid> CreateMatchAsync(PhrasePostMatchIncomingDto incomingDto);
    Task<PhrasePostMatchOutgoingDto> GetMatchByIdAsync(Guid id);
    Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesAsync(PhrasePostMatchParameters requestParams);
}
