using Domain.Enums;

namespace Application.Abstractions;

public interface IResourceApisManager
{
    Task<string> GetPostContentAsync(string url, ResourceSite resourceSite);
}
