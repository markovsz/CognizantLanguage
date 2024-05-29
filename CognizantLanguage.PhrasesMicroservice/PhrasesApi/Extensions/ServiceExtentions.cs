using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace PhrasesApi.Extensions;

public static class ServiceExtentions
{
    public static void ConfigureDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("dbConnection"), 
            b => b.MigrationsAssembly("Infrastructure")));
    }
}
