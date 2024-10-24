using Application.Abstractions;
using Application.Services;
using Domain.Abstractions;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace PhrasesApi.Extensions;

public static class ServiceExtentions
{
    public static void ConfigureDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("dbConnection"), 
            b => b.MigrationsAssembly("Infrastructure")));
    }

    public static void ConfigureRepositories(this IServiceCollection services)
    {
        services.AddScoped<IPhrasesRepository, PhrasesRepository>();
        services.AddScoped<ILanguagesRepository, LanguagesRepository>();
        services.AddScoped<ITranslatedPhrasesRepository, TranslatedPhrasesRepository>();
    }

    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IPhrasesService, PhrasesService>();
        services.AddScoped<ILanguagesService, LanguagesService>();
        services.AddScoped<ITranslatedPhrasesService, TranslatedPhrasesService>();
    }
}
