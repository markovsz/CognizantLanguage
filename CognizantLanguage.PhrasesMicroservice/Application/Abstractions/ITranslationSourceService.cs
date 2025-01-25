using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface ITranslationSourceService
{
    Task<IEnumerable<TranslationSourceOutgoingDto>> GetAsync();
    Task<TranslationSourceOutgoingDto> GetByIdAsync(Guid id);
}
