using Domain.Entities;
using Domain.Models;
using Infrastructure.ModelConfigs;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class RepositoryContext : DbContext
{
	public DbSet<Resource> Resources { get; set; }
	public DbSet<Post> Posts { get; set; }
	public DbSet<PhrasePostMatch> PhrasePostMatches { get; set; }

	public RepositoryContext(DbContextOptions options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		builder.Entity<Resource>().ToTable("Resources");
		builder.Entity<Post>().ToTable("Posts");
		builder.Entity<PhrasePostMatch>().ToTable("PhrasePostMatches");

		builder.Entity<ViewPostModel>().HasNoKey();

		builder.ApplyConfiguration(new ResourceModelConfig());
	}
}
