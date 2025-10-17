using Application.Abstractions;
using Application.DTOs;
using Microsoft.Extensions.Configuration;
using OpenIddict.Client;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly OpenIddictClientService _openIddictClientService;
    private readonly IConfiguration _configuration;

    public AuthService(
        OpenIddictClientService openIddictClientService,
        IConfiguration configuration)
    {
        _openIddictClientService = openIddictClientService;
        _configuration = configuration;
    }

    public async Task<TokensPairOutgoingDto> GetRedditTokensAsync()
    {
        var redditConfig = _configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Reddit");

        var rqst = new OpenIddictClientModels.ClientCredentialsAuthenticationRequest()
        {
            Issuer = new Uri(redditConfig["Issuer"]),
            Properties = new Dictionary<string, string?>(){
                {
                    redditConfig["Username"], 
                    redditConfig["Password"] 
                } 
            }
        };
        var result = await _openIddictClientService.AuthenticateWithClientCredentialsAsync(rqst);

        if (result.AccessToken == null)
            throw new InvalidOperationException("tokens pair isn't valid");

        return new TokensPairOutgoingDto()
        {
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken
        };
    }
}
