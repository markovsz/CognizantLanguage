using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.RequestParameters;

namespace Application.Services;

public class TranslatedPhrasesService : ITranslatedPhrasesService
{
	private readonly IPhrasesService _phrasesService;
    private readonly ITranslatedPhrasesRepository _translatedPhrasesRepository;
	private readonly ITranslationApiManager _translationManager;
	private readonly ITranslationSourceRepository _translationSourceRepository;
    private readonly ILanguagesRepository _languagesRepository;
    private readonly IMapper _mapper;

	public TranslatedPhrasesService(
        IPhrasesService phrasesService,
		ITranslatedPhrasesRepository translatedPhrasesRepository,
		ITranslationApiManager translationManager,
		ITranslationSourceRepository translationSourceRepository,
        ILanguagesRepository languagesRepository,
        IMapper mapper)
	{
        _phrasesService = phrasesService;
		_translatedPhrasesRepository = translatedPhrasesRepository;
		_translationManager = translationManager;
		_translationSourceRepository = translationSourceRepository;
		_languagesRepository = languagesRepository;
        _mapper = mapper;
	}

	public async Task<Guid> CreateAsync(TranslatedPhraseIncomingDto incomingDto)
	{
		Domain.Enums.TranslationSource translationSourceEnum;
		if (!Enum.TryParse(incomingDto.TranslationSource, out translationSourceEnum))
			throw new InvalidOperationException("invalid translation source");

		var mappedTranslatedPhrase = _mapper.Map<TranslatedPhrase>(incomingDto);

		var createdPhraseId = await _phrasesService.CreateAsync(incomingDto.Phrase);
		mappedTranslatedPhrase.PhraseId = createdPhraseId;

		var targetLanguage = await _languagesRepository.GetByShortNameAsync(incomingDto.TargetLanguageShort, false);
		mappedTranslatedPhrase.TargetLanguageId = targetLanguage.Id;
		
		//to be sure that letters' case is valid
		var translationSource = await _translationSourceRepository.GetByNameAsync(Enum.GetName(translationSourceEnum)); 
        var createdTranslationSource = translationSource;
        mappedTranslatedPhrase.TranslationSourceId = createdTranslationSource.Id;

        if (translationSourceEnum != Domain.Enums.TranslationSource.Custom)
		{
			var translateDto = _mapper.Map<TextTranslationIncomingDto>(incomingDto);
			var translated = await _translationManager.TranslateAsync(translateDto);
			mappedTranslatedPhrase.Translation = translated.TranslatedText;
			
			var sourceLanguage = await _languagesRepository.GetByShortNameAsync(translated.SourceLanguage.ShortName, false);
            mappedTranslatedPhrase.SourceLanguageId = sourceLanguage.Id;
        }
		else
		{
            var sourceLanguage = await _languagesRepository.GetByShortNameAsync(incomingDto.SourceLanguageShort, false);
            mappedTranslatedPhrase.SourceLanguageId = sourceLanguage.Id;
        }

		await _translatedPhrasesRepository.CreateAsync(mappedTranslatedPhrase);
        await _translatedPhrasesRepository.SaveChangesAsync();
        return mappedTranslatedPhrase.Id;
	}

	public async Task<TranslatedPhrasesListOutgoingDto> GetAsync(TranslatedPhraseParams parameters)
	{
		var phrases = await _translatedPhrasesRepository.GetAsync(parameters);
		var mappedPhrases = _mapper.Map<TranslatedPhrasesListOutgoingDto>(phrases);
		return mappedPhrases;
	}

    public async Task<TranslatedPhraseOutgoingDto> GetByIdAsync(Guid id)
    {
        var phrase = await _translatedPhrasesRepository.GetByIdAsync(id, false);
		if (phrase == null)
			throw new NotFoundException();
        var mappedPhrase = _mapper.Map<TranslatedPhraseOutgoingDto>(phrase);
        return mappedPhrase;
    }

    public async Task DeleteByIdAsync(Guid id)
    {
		var phrase = await _translatedPhrasesRepository.GetByIdAsync(id, false);
		if (phrase == null)
			throw new NotFoundException();
		_translatedPhrasesRepository.Delete(phrase);
		await _translatedPhrasesRepository.SaveChangesAsync();
    }
}
