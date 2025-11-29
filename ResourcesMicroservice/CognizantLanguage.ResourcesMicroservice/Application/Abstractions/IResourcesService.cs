using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IResourcesService
{
    Task<ResourceOutgoingDto> GetResourceByIdAsync(Guid id);
    Task<IEnumerable<ResourceOutgoingDto>> GetResourcesAsync();
}
