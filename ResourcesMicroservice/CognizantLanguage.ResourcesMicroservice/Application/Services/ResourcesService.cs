using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Exceptions;
using Domain.Models;

namespace Application.Services;

public class ResourcesService : IResourcesService
{
    private readonly IResourcesRepository _resourcesRepository;
    private readonly IMapper _mapper;

    public ResourcesService(
        IResourcesRepository resourcesRepository,
        IMapper mapper)
    {
        _resourcesRepository = resourcesRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResourceOutgoingDto>> GetResourcesAsync()
    {
        var resources = await _resourcesRepository.GetAsync();
        var mappedResources = _mapper.Map<IEnumerable<ResourceOutgoingDto>>(resources);
        return mappedResources;
    }

    public async Task<ResourceOutgoingDto> GetResourceByIdAsync(Guid id)
    {
        var resource = await _resourcesRepository.GetByIdAsync(id);
        if (resource is null)
            throw new NotFoundException("entity with such an id is not found");

        var mappedResource = _mapper.Map<ResourceOutgoingDto>(resource);
        return mappedResource;
    }
}
