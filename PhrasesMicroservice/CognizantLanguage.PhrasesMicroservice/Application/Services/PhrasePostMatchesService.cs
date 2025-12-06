using Application.Abstractions;
using Application.DTOs.Incoming;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Services;

public class PhrasePostMatchesService : IPhrasePostMatchesService
{
    private readonly IPhrasePostMatchesRepository _phrasePostMatchesRepository;
    private readonly IMapper _mapper;

    public PhrasePostMatchesService(
        IPhrasePostMatchesRepository phrasePostMatchesRepository,
        IMapper mapper)
    {
        _phrasePostMatchesRepository = phrasePostMatchesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(PhrasePostMatchIncomingDto incomingDto)
    {
        var entity = _mapper.Map<PhrasePostMatch>(incomingDto);
        await _phrasePostMatchesRepository.CreateAsync(entity);
        return entity.Id;
    }
}
