using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ModelConfigs;
public class PhraseTypeModelConfig : IEntityTypeConfiguration<PhraseType>
{
    public void Configure(EntityTypeBuilder<PhraseType> builder)
    {
        builder.HasData(
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Noun" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Verb" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Determiner" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Preposition" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Adverb" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Adjective" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Pronoun" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Conjunction" },
            new PhraseType(){ Id = Guid.NewGuid(), Name = "Interjections" }
        );
    }
}
