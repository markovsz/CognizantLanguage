using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.RequestParameters;

namespace Application.Services;

public class MemorizedPhrasesService : IMemorizedPhrasesService
{
    private readonly IMemorizedPhrasesRepository _memorizedPhrasesRepository;
    private readonly ITranslatedPhrasesRepository _translatedPhrasesRepository;
    private readonly IMapper _mapper;

    public MemorizedPhrasesService(
        IMemorizedPhrasesRepository memorizedPhrasesRepository,
        ITranslatedPhrasesRepository translatedPhrasesRepository,
        IMapper mapper)
    {
        _memorizedPhrasesRepository = memorizedPhrasesRepository;
        _translatedPhrasesRepository = translatedPhrasesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(MemorizedPhraseIncomingDto incomingDto)
    {
        var mappedMemDto = _mapper.Map<MemorizedPhrase>(incomingDto);
        if (incomingDto.Phrase is not null)
        {
            var mappedTranslatedDto = _mapper.Map<TranslatedPhrase>(incomingDto.Phrase);
            var createdTranslatedPhrase = await _translatedPhrasesRepository.CreateAsync(mappedTranslatedDto);
            if (createdTranslatedPhrase is null)
                throw new BadRequestException();

            mappedMemDto.TranslatedPhraseId = createdTranslatedPhrase.Id;
        }

        mappedMemDto.UpdateStage();
        var createdMemPhrase = await _memorizedPhrasesRepository.CreateAsync(mappedMemDto);

        if(incomingDto.Phrase is null)    
            throw new BadRequestException();

        return createdMemPhrase.Id;
    }

    public async Task<IEnumerable<MemorizedPhraseOutgoingDto>> GetAsync()
    {
        var phrases = await _memorizedPhrasesRepository.GetAsync();
        var mappedPhrases = _mapper.Map<IEnumerable<MemorizedPhraseOutgoingDto>>(phrases);
        return mappedPhrases;
    }

    public async Task<MemorizedPhraseOutgoingDto> GetByIdAsync(Guid id)
    {
        var phrase = await _memorizedPhrasesRepository.GetByIdAsync(id, false);
        var mappedPhrase = _mapper.Map<MemorizedPhraseOutgoingDto>(phrase);
        return mappedPhrase;
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var phrase = await _memorizedPhrasesRepository.GetByIdAsync(id, false);
        if (phrase is null)
            throw new NotFoundException();
        _memorizedPhrasesRepository.Delete(phrase);
        await _memorizedPhrasesRepository.SaveChangesAsync();
    }
}
