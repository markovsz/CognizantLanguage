using Application.DTOs;

namespace Application.Abstractions;

public interface IAuthService
{
    Task<TokensPairOutgoingDto> GetRedditTokensAsync();
}
