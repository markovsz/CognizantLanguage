using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ModelConfigs;

public class LanguageModelConfig : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        var langs = new List<Language>()
        {
            new Language() { Id = Guid.Parse("8C83AED7-0AD6-44E7-8635-7C2EF3B00817"), Name = "Russian", ShortName = "ru" },
            new Language() { Id = Guid.Parse("0E05B8DB-EA31-4D6C-8937-BD1AA8964953"), Name = "English", ShortName = "en" },
            new Language() { Id = Guid.Parse("92B2AE29-DFB2-45EC-9780-04CE7CE45543"), Name = "Spanish", ShortName = "es" }
        };

        builder.HasData(langs);
    }
}
