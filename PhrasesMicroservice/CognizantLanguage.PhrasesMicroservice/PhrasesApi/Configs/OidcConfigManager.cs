using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace PhrasesApi.Configs;

public class OidcConfigManager : IConfigurationManager<OpenIdConnectConfiguration>
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public OidcConfigManager(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(CancellationToken cancel)
    {
        using var httpClient = _httpClientFactory.CreateClient("auth_server");
        var jwksUri = _config.GetSection("OAuth").GetValue<string>("LocalIssuer") + "/.well-known/jwks";
        var jwksJson = await httpClient.GetStringAsync(jwksUri);
        var jwks = new JsonWebKeySet(jwksJson);

        var config = new OpenIdConnectConfiguration();
        foreach (var key in jwks.Keys)
        {
            config.SigningKeys.Add(key);
        }

        return config;
    }

    public void RequestRefresh()
    {
    }
}
