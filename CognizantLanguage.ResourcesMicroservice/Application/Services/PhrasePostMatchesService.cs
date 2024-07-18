using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Models;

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

    public async Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesByPostIdAsync(Guid postId)
    {
        var matches = _phrasePostMatchesRepository.GetMatchesByPostIdAsync(postId);
        var mappedMatches = _mapper.Map<IEnumerable<PhrasePostMatchOutgoingDto>>(matches);
        return mappedMatches;
    }

    public async Task<IEnumerable<PhrasePostMatchOutgoingDto>> GetMatchesByPhraseIdAsync(Guid phraseId)
    {
        var matches = _phrasePostMatchesRepository.GetMatchesByPostIdAsync(phraseId);
        var mappedMatches = _mapper.Map<IEnumerable<PhrasePostMatchOutgoingDto>>(matches);
        return mappedMatches;
    }

    public async Task DeleteMatchAsync(Guid id)
    {
        await _phrasePostMatchesRepository.DeleteByIdAsync(id);
    }
}
