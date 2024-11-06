using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Resources;

namespace Infrastructure.ModelConfigs;

public class TranslationSourceModelConfig : IEntityTypeConfiguration<TranslationSource>
{
    public void Configure(EntityTypeBuilder<TranslationSource> builder)
    {
        var resources = new List<TranslationSource>();
        foreach (var resourceSiteName in Enum.GetNames<Domain.Enums.TranslationSource>())
            resources.Add(new TranslationSource() { Id = Guid.NewGuid(), Name = resourceSiteName });

        builder.HasData(resources);
    }
}
