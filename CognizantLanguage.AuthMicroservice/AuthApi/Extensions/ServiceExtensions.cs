using Domain.Entities;
using Infrastructure.Db;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

    public static void ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(e => e.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie();
    }

    public static void ConfigureIdentity(this IServiceCollection services)
    {
        services.AddIdentity<User, Role>()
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
