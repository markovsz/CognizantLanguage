using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ModelConfigs;

public class ResourceModelConfig : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        var entries = new Dictionary<string, Guid>();
        entries.Add("Reddit", Guid.Parse("4B4BF47C-036F-4EB6-9DFD-1487079D5029"));
        entries.Add("Twitter", Guid.Parse("0FC330A6-497C-4ECE-9B30-200A38A7F378"));
        entries.Add("None", Guid.Parse("D470235F-77FB-402B-A46D-27913E81D012"));

        //check if seed's data matches enum's data
        var enumNames = Enum.GetNames<ResourceSite>();
        if (enumNames.Length != entries.Count)
            throw new Exception("seed and enum mismatch");

        var resources = new List<Resource>();
        foreach (var resourceSiteName in enumNames)
        {
            Guid id;
            if (!entries.TryGetValue(resourceSiteName, out id))
                throw new Exception("seed and enum mismatch");
            resources.Add(new Resource() { Id = id, Name = resourceSiteName });
        }

        builder.HasData(resources);
    }
}
