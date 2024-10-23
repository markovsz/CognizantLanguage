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
	private ITranslatedPhrasesRepository _translatedPhrasesRepository;
	private IMapper _mapper;
	public TranslatedPhrasesService(
		ITranslatedPhrasesRepository translatedPhrasesRepository,
		IMapper mapper)
	{
		_translatedPhrasesRepository = translatedPhrasesRepository;
		_mapper = mapper;
	}

	public async Task<Guid> CreateAsync(TranslatedPhraseIncomingDto incomingDto)
	{
		_translatedPhrasesRepository.GetAsync();

		var mappedDto = _mapper.Map<TranslatedPhrase>(incomingDto);
		var res = await _translatedPhrasesRepository.CreateAsync(mappedDto);
		return res.Id;
	}

	public async Task<IEnumerable<TranslatedPhraseOutgoingDto>> GetAsync(TranslatedPhraseParams parameters)
	{
		var phrases = await _translatedPhrasesRepository.GetAsync(parameters);
		var mappedPhrases = _mapper.Map<IEnumerable<TranslatedPhraseOutgoingDto>>(phrases);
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
		if (phrase != null)
			throw new NotFoundException();
		_translatedPhrasesRepository.Delete(phrase);
    }
}
