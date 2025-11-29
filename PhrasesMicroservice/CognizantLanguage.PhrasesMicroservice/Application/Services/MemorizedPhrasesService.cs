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
    private readonly ITranslatedPhrasesRepository _translatedPhrasesRepository;
    private readonly IMapper _mapper;

    public MemorizedPhrasesService(
        IMemorizedPhrasesRepository memorizedPhrasesRepository,
        ITranslatedPhrasesService translatedPhrasesService,
        ITranslatedPhrasesRepository translatedPhrasesRepository,
        IMapper mapper)
    {
        _memorizedPhrasesRepository = memorizedPhrasesRepository;
        _translatedPhrasesService = translatedPhrasesService;
        _translatedPhrasesRepository = translatedPhrasesRepository;
        _mapper = mapper;
    }

    public async Task<Guid> CreateAsync(MemorizedPhraseIncomingDto incomingDto, Guid userId)
    {
        if (incomingDto.TranslatedPhrase is null ||
            incomingDto.TranslatedContextPhrase is null)
            throw new InvalidOperationException();

        TranslatedPhrase translatedPhrase;

        if (incomingDto.TranslatedPhraseId is not null)
        {
            translatedPhrase = await _translatedPhrasesRepository.GetByIdAsync(incomingDto.TranslatedPhraseId.Value, false);
            if (translatedPhrase is null)
                throw new InvalidOperationException("haven't found any valid related translated phrase");
        }
        else
        {
            translatedPhrase = await _translatedPhrasesRepository.GetByContentAsync(incomingDto.TranslatedPhrase.Phrase.Text, false);
        }

        if (translatedPhrase is not null)
        {
            var existingMemPhrase = await _memorizedPhrasesRepository.GetByUserAndTranslatedIdAsync(translatedPhrase.Id, userId, false);

            if (existingMemPhrase is not null)
                throw new InvalidOperationException("cannot create a duplicate of existing memorized phrase");
        }

        var mappedMemPhrase = _mapper.Map<MemorizedPhrase>(incomingDto);

        mappedMemPhrase.UserId = userId;
        Guid createdTranslatedPhraseId = Guid.Empty;

        if (incomingDto.TranslatedPhraseId is null)
        {
            createdTranslatedPhraseId = await _translatedPhrasesService.CreateAsync(incomingDto.TranslatedPhrase);
            mappedMemPhrase.TranslatedPhraseId = createdTranslatedPhraseId;
        }
        else
        {
            mappedMemPhrase.TranslatedPhraseId = incomingDto.TranslatedPhraseId.Value;
        }
        mappedMemPhrase.TranslatedPhrase = null;

        if (incomingDto.TranslatedContextPhraseId is null)
        {
            mappedMemPhrase.TranslatedContextPhraseId = createdTranslatedPhraseId;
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
