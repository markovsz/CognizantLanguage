using Application.Abstractions;
using Application.Services;
using Domain.Abstractions;
using Domain.Exceptions;
using Infrastructure;
using Infrastructure.Models;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using PhrasesApi.Configs;
using Quartz;
using ResourcesApi.Filters;

namespace ResourcesApi.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(opts => opts.UseSqlServer(configuration.GetConnectionString("dbConnection"),
            m => m.MigrationsAssembly("Infrastructure")));
    }

    public static void ConfigureRepositories(this IServiceCollection services)
    {
        services.AddScoped<IPhrasePostMatchesRepository, PhrasePostMatchesRepository>();
        services.AddScoped<IPostsRepository, PostsRepository>();
        services.AddScoped<IResourcesRepository, ResourcesRepository>();
    }

    public static void ConfigureHttpClient(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient("auth_server", e =>
        {
            e.BaseAddress = new Uri(config.GetSection("AuthDomain").Value);
        });
    }

    public static void ConfigureOauth(this IServiceCollection services, IConfiguration config)
    {
        var oauthConfig = config.GetSection("Oauth");

        IdentityModelEventSource.ShowPII = true;

        services.AddAuthentication(e =>
        {
            e.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            e.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })

        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.Authority = oauthConfig["LocalIssuer"];

            options.ConfigurationManager = new OidcConfigManager(
                services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>(),
                config);

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = oauthConfig["Issuer"],
            };


            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine($"Authentication failed: {context.Exception}");
                    throw new InvalidOperationException($"auth token isn't valid");
                }
            };
        });
    }

    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IPhrasePostMatchesService, PhrasePostMatchesService>();
        services.AddScoped<IPostsService, PostsService>();
        services.AddScoped<IResourcesService, ResourcesService>();
        services.AddScoped<IUrlManipulationService, UrlManipulationService>();
    }

    public static void ConfigureApisManager(this IServiceCollection services)
    {
        services.AddScoped<IRedditApiService, RedditApiService>();
        services.AddScoped<IResourceApisManager, ResourceApisManager>();
    }

    public static void ConfigureFilters(this IServiceCollection services)
    {
        services.AddScoped<ExtractUserIdFilter>();
    }

    public static void ConfigureQuartz(this IServiceCollection services)
    {
        services.AddQuartz(e =>
        {
            e.UseDefaultThreadPool(x => x.MaxConcurrency = 5);
        });

        services.AddQuartzHostedService(e =>
        {
            e.AwaitApplicationStarted = true;
            e.WaitForJobsToComplete = true;
        });
    }

    public static void ConfigureSecrets(this IServiceCollection services)
    {
        services.Configure<AuthTokensPair>(e => 
        { 
            e.AccessToken = ""; 
            e.RefreshToken = ""; 
        });
    }
}
