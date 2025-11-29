using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.RequestParameters;

namespace Application.Services;

public class PhrasesService : IPhrasesService
{
    private readonly IPhrasesRepository _phrasesRepository;
    private readonly IMapper _mapper;

    public PhrasesService(IPhrasesRepository phrasesRepository, IMapper mapper)
    {
        _phrasesRepository = phrasesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(PhraseIncomingDto incomingDto)
    {
        var mappedPhrase = _mapper.Map<Phrase>(incomingDto);
        var repoPhrase = await _phrasesRepository.GetCopyAsync(mappedPhrase);
        if(repoPhrase is not null)
            return repoPhrase.Id;

        await _phrasesRepository.CreateAsync(mappedPhrase);
        await _phrasesRepository.SaveChangesAsync();
        return mappedPhrase.Id;
    }

    public async Task<IEnumerable<PhraseOutgoingDto>> GetAsync(PhraseParams parameters)
    {
        var phrase = await _phrasesRepository.GetAsync(parameters);
        var phraseDto = _mapper.Map<IEnumerable<PhraseOutgoingDto>>(phrase);
        return phraseDto;
    }
}
