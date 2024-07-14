using Application.Abstractions;
using Application.Services;
using Domain.Abstractions;
﻿using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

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
}
