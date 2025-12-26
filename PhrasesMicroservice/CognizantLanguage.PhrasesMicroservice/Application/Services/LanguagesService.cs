using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Services;

public class LanguagesService : ILanguagesService
{
    private readonly ILanguagesRepository _languagesRepository;
    private readonly IMapper _mapper;

    public LanguagesService(
        ILanguagesRepository languagesRepository,
        IMapper mapper)
    {
        _languagesRepository = languagesRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LanguageOutgoingDto>> GetAsync()
    {
        var languages = await _languagesRepository.GetAsync();
        var languagesMapped = _mapper.Map<IEnumerable<LanguageOutgoingDto>>(languages);
        return languagesMapped;
    }

    public async Task<LanguageOutgoingDto> GetByIdAsync(Guid id)
    {
        var language = await _languagesRepository.GetByIdAsync(id, false);
        var languageMapped = _mapper.Map<LanguageOutgoingDto>(language);
        return languageMapped;
    }

    public async Task<LanguageOutgoingDto> GetByNameAsync(string name)
    {
        var language = await _languagesRepository.GetByNameAsync(name, false);
        var languageMapped = _mapper.Map<LanguageOutgoingDto>(language);
        return languageMapped;
    }
}
