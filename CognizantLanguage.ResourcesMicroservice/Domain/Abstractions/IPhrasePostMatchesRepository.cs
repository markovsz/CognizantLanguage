using Domain.Models;

namespace Domain.Abstractions;

public interface IPhrasePostMatchesRepository
{
    Task CreateAsync(PhrasePostMatch entity);
    Task<PhrasePostMatch> GetByIdAsync(Guid id);
    Task<IEnumerable<PhrasePostMatch>> GetMatchesByPhraseIdAsync(Guid phraseId);
    Task<IEnumerable<PhrasePostMatch>> GetMatchesByPostIdAsync(Guid postId);
    Task DeleteByIdAsync(Guid id);
}
