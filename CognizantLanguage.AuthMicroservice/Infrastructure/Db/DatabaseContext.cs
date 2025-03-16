using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Db;

public class DatabaseContext : IdentityDbContext<User, Role, Guid>
{
	public DatabaseContext(DbContextOptions options)
		: base(options)
	{
	}

	public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
	}
}
