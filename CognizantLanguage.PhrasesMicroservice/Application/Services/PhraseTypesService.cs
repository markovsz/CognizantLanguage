using Application.Abstractions;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;

namespace Application.Services;

public class PhraseTypesService : IPhraseTypesService
{
    private readonly IPhraseTypesRepository _phraseTypesRepository;
    private readonly IMapper _mapper;

    public PhraseTypesService(
        IPhraseTypesRepository phraseTypesRepository,
        IMapper mapper)
    {
        _phraseTypesRepository = phraseTypesRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PhraseTypeOutgoingDto>> GetAsync()
    {
        var phraseTypes = await _phraseTypesRepository.GetAsync();
        var phraseTypesMapped = _mapper.Map<IEnumerable<PhraseTypeOutgoingDto>>(phraseTypes);
        return phraseTypesMapped;
    }
}
