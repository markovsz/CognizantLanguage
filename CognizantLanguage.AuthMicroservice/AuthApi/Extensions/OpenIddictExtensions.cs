using Infrastructure.Db;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AuthApi.Extensions;

public static class OpenIddictExtensions
{
    public static OpenIddictBuilder ConfigureOpenIddictCore(this OpenIddictBuilder builder)
    {
        builder.AddCore(opt =>
        {
            opt.UseEntityFrameworkCore()
               .UseDbContext<DatabaseContext>()
               .ReplaceDefaultEntities<Guid>();
        });
        return builder;
    }

    public static OpenIddictBuilder ConfigureOpenIddictClient(this OpenIddictBuilder builder, IConfiguration configuration)
    {
        var googleCredentials = configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Google");
        builder.AddClient(opt => 
        {
            opt.UseWebProviders()
                .AddGoogle(e =>
                {
                    e.SetClientId(googleCredentials.GetValue<string>("ClientId"));
                    e.SetClientSecret(googleCredentials.GetValue<string>("ClientSecret"));
                    e.SetRedirectUri(googleCredentials.GetValue<string>("RedirectUri"));
                });
        });
        return builder;
    }

    public static OpenIddictBuilder ConfigureOpenIddictServer(this OpenIddictBuilder builder)
    {
        builder.AddServer(options =>
        {
            options.SetTokenEndpointUris("connect/token");

            options.AllowAuthorizationCodeFlow();

            options.UseAspNetCore()
                   .EnableTokenEndpointPassthrough();
        });

        return builder;
    }

    public static OpenIddictBuilder ConfigureOpenIddictValidation(this OpenIddictBuilder builder)
    {

        return builder;
    }
}
