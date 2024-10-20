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
		CreateMap<PhraseUpdateDto, Phrase>();
	}
}
