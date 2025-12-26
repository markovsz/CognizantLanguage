using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface ILanguagesService
{
    Task<IEnumerable<LanguageOutgoingDto>> GetAsync();
    Task<LanguageOutgoingDto> GetByIdAsync(Guid id);
    Task<LanguageOutgoingDto> GetByNameAsync(string name);
}
