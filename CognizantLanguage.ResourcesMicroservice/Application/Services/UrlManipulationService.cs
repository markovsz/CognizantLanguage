using Application.Abstractions;
using Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace Application.Services;

public class UrlManipulationService : IUrlManipulationService
{
    private readonly IConfiguration _config;

    public UrlManipulationService(IConfiguration config)
    {
        _config = config;
    }

    public ResourceSite GetResourceSiteByUrl(string url)
    {
        var uri = new Uri(url);
        var configSection = _config.GetSection("ResourceSiteDomains");
        ResourceSite resourceSite = ResourceSite.None;
        foreach(var resourceSiteName in Enum.GetNames<ResourceSite>())
        {
            var resourceSiteDomainUrl = configSection.GetSection($"{resourceSiteName}").Value;
            if (uri.Host.Contains(resourceSiteDomainUrl))
            {
                bool succeed = Enum.TryParse(resourceSiteName, out resourceSite);
                if (!succeed)
                    throw new Exception("cannot convert enum name back");
                break;
            }
        }

        return resourceSite;
    }

    public bool ValidateResourceSiteAndUrl(ResourceSite resourceSite, string url)
    {
        var uri = new Uri(url);
        var resourceSiteName = Enum.GetName(resourceSite);
        var resourceSiteDomainUrl = _config.GetSection("ResourceSiteDomains").GetSection($"{resourceSiteName}").Value;
        return uri.Host.Contains(resourceSiteDomainUrl);
    }
}
