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
    private readonly ITranslatedPhrasesService _translatedPhrasesService;
    private readonly IMapper _mapper;

    public MemorizedPhrasesService(
        IMemorizedPhrasesRepository memorizedPhrasesRepository,
        ITranslatedPhrasesService translatedPhrasesService,
        IMapper mapper)
    {
        _memorizedPhrasesRepository = memorizedPhrasesRepository;
        _translatedPhrasesService = translatedPhrasesService;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(MemorizedPhraseIncomingDto incomingDto, Guid userId)
    {
        if (incomingDto.TranslatedPhrase is null ||
            incomingDto.TranslatedContextPhrase is null)
            throw new BadRequestException();

        var mappedMemPhrase = _mapper.Map<MemorizedPhrase>(incomingDto);

        mappedMemPhrase.UserId = userId;
        if (incomingDto.TranslatedPhraseId is null)
        {
            var createdTranslatedPhraseId = await _translatedPhrasesService.CreateAsync(incomingDto.TranslatedPhrase);
            mappedMemPhrase.TranslatedPhraseId = createdTranslatedPhraseId;
        }
        else
        {
            mappedMemPhrase.TranslatedPhraseId = incomingDto.TranslatedPhraseId.Value;
        }
        mappedMemPhrase.TranslatedPhrase = null;

        if (incomingDto.TranslatedContextPhraseId is null)
        {
            var createdTranslatedContextId = await _translatedPhrasesService.CreateAsync(incomingDto.TranslatedContextPhrase);
            mappedMemPhrase.TranslatedContextPhraseId = createdTranslatedContextId;
        }
        else
        {
            mappedMemPhrase.TranslatedContextPhraseId = incomingDto.TranslatedContextPhraseId.Value;
        }
        mappedMemPhrase.TranslatedContextPhrase = null;

        mappedMemPhrase.UpdateStage();

        await _memorizedPhrasesRepository.CreateAsync(mappedMemPhrase);
        await _memorizedPhrasesRepository.SaveChangesAsync();

        return mappedMemPhrase.Id;
    }

    public async Task<MemorizedPhrasesListOutgoingDto> GetAsync(MemorizedPhraseParams parameters)
    {
        var phrases = await _memorizedPhrasesRepository.GetAsync(parameters);
        var mappedPhrases = _mapper.Map<MemorizedPhrasesListOutgoingDto>(phrases);
        return mappedPhrases;
    }

    public async Task<MemorizedPhraseOutgoingDto> GetByIdAsync(Guid id, Guid userId)
    {
        var phrase = await _memorizedPhrasesRepository.GetByIdAsync(id, false);
        if (phrase is null)
            throw new NotFoundException();
        if (phrase.UserId != userId)
            throw new ForbidException();
        var mappedPhrase = _mapper.Map<MemorizedPhraseOutgoingDto>(phrase);
        return mappedPhrase;
    }

    public async Task SetNewPhraseStageAsync(Guid id, Guid userId)
    {
        var phrase = await _memorizedPhrasesRepository.GetByIdAsync(id, true);
        if (phrase is null)
            throw new NotFoundException();
        if (phrase.UserId != userId)
            throw new ForbidException();
        phrase.UpdateStage();
        await _memorizedPhrasesRepository.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id, Guid userId)
    {
        var phrase = await _memorizedPhrasesRepository.GetByIdAsync(id, false);
        if (phrase is null)
            throw new NotFoundException();
        if (phrase.UserId != userId)
            throw new ForbidException();
        _memorizedPhrasesRepository.Delete(phrase);
        await _memorizedPhrasesRepository.SaveChangesAsync();
    }
}
