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
            case ResourceSite.Twitter:
                throw new NotSupportedException("not yet supported");
            case ResourceSite.None:
                throw new NotSupportedException("not yet supported");

            default:
                throw new ArgumentException("unknown resource site");
        }

        return response;
    }
}
