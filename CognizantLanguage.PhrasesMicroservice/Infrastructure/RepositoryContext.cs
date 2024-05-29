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

		builder.Entity<Phrase>()
			.HasOne(e => e.PhraseType)
			.WithMany(e => e.Phrases)
			.HasForeignKey(e => e.PhraseTypeId);

		builder.Entity<Phrase>()
			.HasOne(e => e.MemorisationStatus)
			.WithMany(e => e.Phrases)
			.HasForeignKey(e => e.MemorisationStatusId);
	}
}
