using Application.DTOs.Incoming;
using Infrastructure.Extensions;
using Infrastructure.Models;
using Microsoft.Extensions.Options;
using Quartz;

namespace ResourcesApi.Jobs;

public class RedditSessionKeeperJob : IJob
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private IOptions<AuthTokensPair> _tokensPair;

    public RedditSessionKeeperJob(IHttpClientFactory httpClientFactory, IConfiguration config, IOptions<AuthTokensPair> tokensPair)
    {
        _config = config;
        _httpClient = httpClientFactory.CreateClient("auth_server");
        _tokensPair = tokensPair;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var authDomain = _config
            .GetSection("AuthDomain").Value;

        try
        {
            var result = await _httpClient
                .PostWithoutContentAsync<AuthTokensPairIncomingDto>(authDomain + "/api/auth/reddit/connect/authorize");

            _tokensPair.Value.AccessToken = result.AccessToken;
            _tokensPair.Value.RefreshToken = result.RefreshToken;
        }
        catch (Exception ex)
        {

        }

    }
}
