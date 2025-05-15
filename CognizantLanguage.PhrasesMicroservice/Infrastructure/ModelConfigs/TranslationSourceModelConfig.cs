using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ModelConfigs;

public class TranslationSourceModelConfig : IEntityTypeConfiguration<TranslationSource>
{
    public void Configure(EntityTypeBuilder<TranslationSource> builder)
    {
        var entries = new Dictionary<string, Guid>();
        entries.Add("Custom", Guid.Parse("E7D13E15-59E4-44A9-A6A1-B1BBDC68DFEE"));
        entries.Add("LibreTranslate", Guid.Parse("3B98BC17-EBCB-4E0F-AC50-CA4BD12ECA32"));
        entries.Add("ComposedGoogleAndLibreTranslate", Guid.Parse("0F4E438F-1D03-4043-A239-59A064238437"));

        //check if seed's data matches enum's data
        var enumNames = Enum.GetNames<Domain.Enums.TranslationSource>();
        if (enumNames.Length != entries.Count)
            throw new Exception("seed and enum mismatch");

        var resources = new List<TranslationSource>();
        foreach (var resourceSiteName in enumNames)
        {
            Guid id;
            if (!entries.TryGetValue(resourceSiteName, out id))
                throw new Exception("seed and enum mismatch");
            resources.Add(new TranslationSource() { Id = id, Name = resourceSiteName });
        }

        //add seed if all data is correct
        builder.HasData(resources);
    }
}
