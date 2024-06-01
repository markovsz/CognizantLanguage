using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IMemorisationStatusesService
{
    Task<IEnumerable<MemorisationStatusOutgoingDto>> GetAsync();
}
