using Application.Abstractions;
using Application.Services;
using Domain.Abstractions;
﻿using Infrastructure;
using Infrastructure.Models;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Quartz;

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
