using Application.Abstractions;
using Domain.Enums;

namespace Application.Services;

public class ResourceApisManager : IResourceApisManager
{
    private readonly IRedditApiService _redditApiService;

    public ResourceApisManager(IRedditApiService redditApiService)
    {
        _redditApiService = redditApiService;
    }

    public async Task<string> GetPostContentAsync(string url, ResourceSite resourceSite)
    {
        var response = "";
        switch (resourceSite)
        {
            case ResourceSite.Reddit:
                response = await _redditApiService.GetPostContentAsync(url);
                break;
        }

        return response;
    }
}
