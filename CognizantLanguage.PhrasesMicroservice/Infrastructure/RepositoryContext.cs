using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class RepositoryContext : DbContext
{
	public RepositoryContext(DbContextOptions options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.Entity<TranslatedPhrase>()
			.HasOne(e => e.Phrase)
			.WithMany(e => e.TranslatedPhrases)
			.HasForeignKey(e => e.PhraseId);

        builder.Entity<TranslatedPhrase>()
            .HasOne(e => e.SourceLanguage)
            .WithMany(e => e.SourceTranslatedPhrases)
            .HasForeignKey(e => e.SourceLanguageId)
			.OnDelete(DeleteBehavior.NoAction);

        builder.Entity<TranslatedPhrase>()
            .HasOne(e => e.TargetLanguage)
            .WithMany(e => e.TargetTranslatedPhrases)
            .HasForeignKey(e => e.TargetLanguageId)
			.OnDelete(DeleteBehavior.NoAction);
	}
}
