using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Services;

public class PhrasesService : IPhrasesService
{
    private readonly IPhrasesRepository _phrasesRepository;
    private readonly IMapper _mapper;

    public PhrasesService(
        IPhrasesRepository phrasesRepository,
        IMapper mapper)
    {
        _phrasesRepository = phrasesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(PhraseIncomingDto incomingDto)
    {
        var phraseMapped = _mapper.Map<Phrase>(incomingDto);
        var phraseCreated = await _phrasesRepository.CreateAsync(phraseMapped);
        await _phrasesRepository.SaveChangesAsync();
        return phraseCreated.Id;
    }

    public async Task<IEnumerable<PhraseOutgoingDto>> GetAsync()
    {
        var phrases = await _phrasesRepository.GetAsync();
        var phrasesMapped = _mapper.Map<IEnumerable<PhraseOutgoingDto>>(phrases);
        return phrasesMapped;
    }

    public async Task<PhraseOutgoingDto> GetByIdAsync(Guid id)
    {
        var phrase = await _phrasesRepository.GetByIdAsync(id, false);
        var phraseMapped = _mapper.Map<PhraseOutgoingDto>(phrase);
        return phraseMapped;
    }

    public async Task UpdateAsync(Guid id, PhraseUpdateDto incomingDto)
    {
        var phraseMapped = _mapper.Map<Phrase>(incomingDto);
        phraseMapped.Id = id;
        _phrasesRepository.Update(phraseMapped);
        await _phrasesRepository.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var phrase = await _phrasesRepository.GetByIdAsync(id, false);
        _phrasesRepository.Delete(phrase);
        await _phrasesRepository.SaveChangesAsync();
    }
}
