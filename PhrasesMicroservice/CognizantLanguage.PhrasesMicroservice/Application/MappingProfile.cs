using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Entities;
using Domain.Models;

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
		CreateMap<MemorizedPhrase, MemorizedPhraseOutgoingDto>()
			.AfterMap((e, t) => {
				t.HoursUntilExpired = e.HoursUntilExpired();
				t.State = e.GetPhraseState().ToString();
			});
		CreateMap<TranslatedPhraseIncomingDto, TextTranslationIncomingDto>()
            .ForMember(e => e.Text, options => options.MapFrom(t => t.Phrase.Text))
            .ForMember(e => e.SourceLanguage, options => options.MapFrom(t => t.SourceLanguageShort))
			.ForMember(e => e.TargetLanguage, options => options.MapFrom(t => t.TargetLanguageShort));
		CreateMap<PaginatedListModel<TranslatedPhrase>, TranslatedPhrasesListOutgoingDto>();
		CreateMap<PaginatedListModel<MemorizedPhrase>, MemorizedPhrasesListOutgoingDto>();
	}
}
