using Application.Abstractions;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;

namespace Application.Services;

public class TranslationSourceService : ITranslationSourceService
{
    private readonly ITranslationSourceRepository _translationSourceRepository;
    private readonly IMapper _mapper;

    public TranslationSourceService(
        ITranslationSourceRepository translationSourceRepository,
        IMapper mapper)
    {
        _translationSourceRepository = translationSourceRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TranslationSourceOutgoingDto>> GetAsync()
    {
        var sources = await _translationSourceRepository.GetAsync();
        var mappedSources = _mapper.Map<IEnumerable<TranslationSourceOutgoingDto>>(sources);
        return mappedSources;
    }

    public async Task<TranslationSourceOutgoingDto> GetByIdAsync(Guid id)
    {
        var sources = await _translationSourceRepository.GetByIdAsync(id, false);
        var mappedSources = _mapper.Map<TranslationSourceOutgoingDto>(sources);
        return mappedSources;
    }
}
