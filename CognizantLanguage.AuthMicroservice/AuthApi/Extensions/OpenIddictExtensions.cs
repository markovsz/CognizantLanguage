using Infrastructure.Db;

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
            opt.AllowAuthorizationCodeFlow();

            opt.AddDevelopmentEncryptionCertificate()
                .AddDevelopmentSigningCertificate();

            opt.UseAspNetCore()
                .EnableRedirectionEndpointPassthrough();

            opt.UseSystemNetHttp()
                .SetProductInformation(typeof(Program).Assembly);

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
            options.SetTokenEndpointUris("/api/auth/connect/token");
            options.SetAuthorizationEndpointUris("/api/auth/connect/authorize");

            options.AllowAuthorizationCodeFlow();
            //.RequireProofKeyForCodeExchange();

            options
                .AddDevelopmentEncryptionCertificate()
                .AddDevelopmentSigningCertificate();

            options.DisableAccessTokenEncryption();

            options.UseAspNetCore()
                   .EnableTokenEndpointPassthrough()
                   .EnableAuthorizationEndpointPassthrough();
        });

        return builder;
    }

    public static OpenIddictBuilder ConfigureOpenIddictValidation(this OpenIddictBuilder builder)
    {
        builder.AddValidation(options => 
        {
            options.UseLocalServer();

            options.UseAspNetCore();
        });
        
        return builder;
    }
}
