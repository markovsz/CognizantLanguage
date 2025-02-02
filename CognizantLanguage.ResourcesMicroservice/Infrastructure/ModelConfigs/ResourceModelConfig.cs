using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ModelConfigs;

public class ResourceModelConfig : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        var resources = new List<Resource>();
        foreach (var resourceSiteName in Enum.GetNames<ResourceSite>())
            resources.Add(new Resource() { Id = Guid.NewGuid(), Name = resourceSiteName });

        builder.HasData(resources);
    }
}
