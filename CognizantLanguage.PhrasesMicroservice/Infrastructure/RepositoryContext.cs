using Domain.Entities;
using Infrastructure.ModelConfigs;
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

        builder.Entity<Language>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Entity<TranslationSource>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Entity<Phrase>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Entity<TranslatedPhrase>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Entity<MemorizedPhrase>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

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

        builder.Entity<TranslatedPhrase>()
            .HasOne(e => e.TranslationSource)
            .WithMany(e => e.TranslatedPhrases)
            .HasForeignKey(e => e.TranslationSourceId)
			.OnDelete(DeleteBehavior.NoAction);

        builder.Entity<MemorizedPhrase>()
            .HasOne(e => e.Phrase)
            .WithMany(e => e.MemorizedPhrases)
            .HasForeignKey(e => e.PhraseId);

        builder.Entity<MemorizedPhrase>()
            .HasOne(e => e.TranslatedPhrase)
            .WithMany(e => e.MemorizedPhrases)
            .HasForeignKey(e => e.TranslatedPhraseId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<MemorizedPhrase>()
            .HasOne(e => e.TranslatedContextPhrase)
            .WithMany(e => e.MemorizedContextPhrases)
            .HasForeignKey(e => e.TranslatedContextPhraseId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<PhrasePostMatch>()
            .HasOne(e => e.Phrase)
            .WithOne(e => e.PhrasePostMatch)
            .HasForeignKey((PhrasePostMatch e) => e.PhraseId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.ApplyConfiguration(new TranslationSourceModelConfig());
    }
}
