using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Entities;

namespace Application;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<PhrasePostMatchIncomingDto, PhrasePostMatch>();
		CreateMap<PostIncomingDto, Post>();
		CreateMap<Post, PostOutgoingDto>();
		CreateMap<Resource, ResourceOutgoingDto>();
		CreateMap<PhrasePostMatch, PhrasePostMatchOutgoingDto>();
	}
}
