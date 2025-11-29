using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.RequestParameters;

namespace Application.Services;

public class PhrasePostMatchesService : IPhrasePostMatchesService
{
    private IPhrasePostMatchesRepository _phrasePostMatchesRepository;
    private IMapper _mapper;

    public PhrasePostMatchesService(
        IPhrasePostMatchesRepository phrasePostMatchesRepository,
        IMapper mapper)
    {
        _phrasePostMatchesRepository = phrasePostMatchesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateMatchAsync(PhrasePostMatchIncomingDto incomingDto)
    {
        var mappedMatch = _mapper.Map<PhrasePostMatch>(incomingDto);
        mappedMatch.Id = Guid.NewGuid();
        await _phrasePostMatchesRepository.CreateAsync(mappedMatch);
        return mappedMatch.Id;
    }

    public async Task<PhrasePostMatchOutgoingDto> GetMatchByIdAsync(Guid id)
    {
        var match = await _phrasePostMatchesRepository.GetByIdAsync(id);
        if (match is null)
            throw new NotFoundException("entity with such an id is not found");

        var mappedMatch = _mapper.Map<PhrasePostMatchOutgoingDto>(match);
        return mappedMatch;
    }

    public async Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesAsync(PhrasePostMatchParameters requestParams)
    {
        var matches = await _phrasePostMatchesRepository.GetMatchesAsync(requestParams);
        var mappedMatches = _mapper.Map<IEnumerable<PhrasePostMatchOutgoingDto>>(matches);
        return mappedMatches;
    }

    public async Task DeleteMatchAsync(Guid id)
    {
        var match = await _phrasePostMatchesRepository.GetByIdAsync(id);
        if (match is null)
            throw new NotFoundException("entity with such an id is not found");

        await _phrasePostMatchesRepository.DeleteByIdAsync(id);
    }
}
