using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<Phrase, PhraseOutgoingDto>();
        CreateMap<PhraseIncomingDto, Phrase>();
        CreateMap<Language, LanguageOutgoingDto>();
		CreateMap<TranslationSource, TranslationSourceOutgoingDto>();
		CreateMap<TranslatedPhrase, TranslatedPhraseOutgoingDto>();
		CreateMap<TranslatedPhraseIncomingDto, TranslatedPhrase>()
			.ForMember(e => e.TranslationSource, opt => opt.Ignore());
		CreateMap<MemorizedPhraseIncomingDto, MemorizedPhrase>();
		CreateMap<MemorizedPhrase, MemorizedPhraseOutgoingDto>();
	}
}
