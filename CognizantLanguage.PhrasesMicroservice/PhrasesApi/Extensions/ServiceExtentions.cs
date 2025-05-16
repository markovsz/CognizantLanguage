using Application.Abstractions;
using Application.Services;
using Domain.Abstractions;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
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
        services.AddScoped<IPhrasePostMatchesRepository, PhrasePostMatchesRepository>();
        services.AddScoped<ITranslationSourceRepository, TranslationSourceRepository>();
        services.AddScoped<ITranslatedPhrasesRepository, TranslatedPhrasesRepository>();
        services.AddScoped<IMemorizedPhrasesRepository, MemorizedPhrasesRepository>();
    }

    public static void ConfigureHttpClientFactory(this IServiceCollection services, IConfiguration config)
    {
        var baseLibreTranslateAddress = config
            .GetSection("TranslatorApis")
            .GetSection("Libretranslate")
            .GetSection("BaseAddress")
            .Value;

        services.AddHttpClient("libretranslate-api",
            c => c.BaseAddress = new Uri(baseLibreTranslateAddress));

        var baseGoogleTranslateAddress = config
            .GetSection("TranslatorApis")
            .GetSection("GoogleTranslator")
            .GetSection("BaseAddress")
            .Value;

        services.AddHttpClient("google-translate-api",
            c => c.BaseAddress = new Uri(baseGoogleTranslateAddress));
    }

    public static void ConfigureTranslationApiManager(this IServiceCollection services)
    {
        services.AddScoped<IComposedGoogleAndLibreTranslateApiService, ComposedGoogleAndLibreTranslateApiService>();
        services.AddScoped<ILibreTranslateApiService, LibreTranslateApiService>();
        services.AddScoped<ITranslationApiManager, TranslationApiManager>();
    }

    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<ILanguagesService, LanguagesService>();
        services.AddScoped<IPhrasesService, PhrasesService>();
        services.AddScoped<IPhrasePostMatchesService, PhrasePostMatchesService>();
        services.AddScoped<ITranslationSourceService, TranslationSourceService>();
        services.AddScoped<ITranslatedPhrasesService, TranslatedPhrasesService>();
        services.AddScoped<IMemorizedPhrasesService, MemorizedPhrasesService>();
    }
}
