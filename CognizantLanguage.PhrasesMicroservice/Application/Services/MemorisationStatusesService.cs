using Application.Abstractions;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;

namespace Application.Services;

public class MemorisationStatusesService : IMemorisationStatusesService
{
    private readonly IMemorisationStatusesRepository _memorisationStatusesRepository;
    private readonly IMapper _mapper;

    public MemorisationStatusesService(
        IMemorisationStatusesRepository memorisationStatusesRepository,
        IMapper mapper)
    {
        _memorisationStatusesRepository = memorisationStatusesRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemorisationStatusOutgoingDto>> GetAsync()
    {
        var memStatuses = await _memorisationStatusesRepository.GetAsync();
        var memStatusesMapped = _mapper.Map<IEnumerable<MemorisationStatusOutgoingDto>>(memStatuses);
        return memStatusesMapped;
    }
}
