using Application.DTOs.Incoming;

namespace Application.Abstractions;

public interface IPhrasePostMatchesService
{
    Task<Guid> CreateAsync(PhrasePostMatchIncomingDto incomingDto);
}
