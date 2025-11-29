using Domain.Enums;

namespace Application.Abstractions;

public interface IUrlManipulationService // IResourceSitesService
{
    ResourceSite GetResourceSiteByUrl(string url);
    bool ValidateResourceSiteAndUrl(ResourceSite resourceSite, string url);
}
