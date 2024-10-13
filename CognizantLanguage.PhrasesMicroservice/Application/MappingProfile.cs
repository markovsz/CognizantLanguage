using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<PhraseType, PhraseTypeOutgoingDto>();
		CreateMap<Phrase, PhraseOutgoingDto>()
			.ForMember(e => e.PhraseType, x => x.MapFrom(r => r.PhraseType));

		CreateMap<PhraseIncomingDto, Phrase>();
		CreateMap<PhraseUpdateDto, Phrase>();
	}
}
