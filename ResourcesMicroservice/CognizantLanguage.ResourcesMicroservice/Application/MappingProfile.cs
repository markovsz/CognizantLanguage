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
		CreateMap<PhrasePostMatchIncomingDto, PhrasePostMatch>();
		CreateMap<PostIncomingDto, Post>();
		CreateMap<Post, PostOutgoingDto>();
		CreateMap<ViewPostModel, PostOutgoingDto>()
			.AfterMap((e1, e2) => {
				e2.Resource = new ResourceOutgoingDto()
				{
					Id = e1.ResourceId,
					Name = e1.ResourceName
				};
			});
		CreateMap<Resource, ResourceOutgoingDto>();
		CreateMap<PhrasePostMatch, PhrasePostMatchOutgoingDto>();
	}
}
