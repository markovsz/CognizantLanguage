using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IPhrasesService
{
    Task<Guid> CreateAsync(PhraseIncomingDto incomingDto);
    Task<IEnumerable<PhraseOutgoingDto>> GetAsync(PhraseParams parameters);
}
