using Application.Abstractions;
using Application.Services;
﻿using Domain.Entities;
using Infrastructure.Db;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AuthApi.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureDb(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration
            .GetSection("ConnectionStrings")
            .GetValue<string>("sqlConnection");

        services.AddDbContext<DatabaseContext>(opt =>
        {
            opt.UseSqlServer(connectionString, m => m.MigrationsAssembly("Infrastructure"));
            opt.UseOpenIddict<Guid>();
        });
    }

    public static void ConfigureXForwardedHeaders(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;

            options.KnownNetworks.Add(new IPNetwork(IPAddress.Parse("0.0.0.0"), 0));
        });
    }

    public static void ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(e => e.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie();
    }

    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
    }

    public static void ConfigureIdentity(this IServiceCollection services)
    {
        services.AddIdentity<User, Role>(options =>
        {
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+/ ";
        })
                .AddEntityFrameworkStores<DatabaseContext>()
                .AddUserManager<UserManager<User>>()
                .AddRoleManager<RoleManager<Role>>();
    }

    public static void ConfigureOpenIddict(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenIddict()
            .ConfigureOpenIddictCore()
            .ConfigureOpenIddictClient(configuration)
            .ConfigureOpenIddictServer(configuration)
            .ConfigureOpenIddictValidation();
    }

}
