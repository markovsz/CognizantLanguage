using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IPhraseTypesService
{
    Task<IEnumerable<PhraseTypeOutgoingDto>> GetAsync();
}
