using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IPhrasePostMatchesService
{
    Task<Guid> CreateMatchAsync(PhrasePostMatchIncomingDto incomingDto);
    Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesByPostId(Guid postId);
    Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesByPhraseId(Guid phraseId);
}
