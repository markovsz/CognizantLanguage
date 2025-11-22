using Infrastructure.Db;
using OpenIddict.Abstractions;
using OpenIddict.Client;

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
        var redditCredentials = configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Reddit");
        builder.AddClient(opt =>
        {
            opt.AllowAuthorizationCodeFlow();

            opt.AllowClientCredentialsFlow();

            opt.AddDevelopmentEncryptionCertificate()
                .AddDevelopmentSigningCertificate();

            opt.UseAspNetCore()
                .EnableRedirectionEndpointPassthrough();

            opt.UseSystemNetHttp()
                .SetProductInformation(typeof(Program).Assembly);

            opt.AddRegistration(new OpenIddictClientRegistration
            {
                Issuer = new Uri(redditCredentials["Issuer"]),

                Configuration = new OpenIddictConfiguration
                {
                    AuthorizationEndpoint = new Uri(redditCredentials["AuthorizeEndpointUri"]),
                    TokenEndpoint = new Uri(redditCredentials["TokenEndpointUri"]),
                    GrantTypesSupported = { "client_credentials" }
                },

                ClientId = redditCredentials["ClientId"],
                ClientSecret = redditCredentials["ClientSecret"],
                Scopes = { "read", "identity" }
            });

            opt.UseWebProviders()
                .AddGoogle(e =>
                {
                    e.SetClientId(googleCredentials.GetValue<string>("ClientId"));
                    e.SetClientSecret(googleCredentials.GetValue<string>("ClientSecret"));
                    e.SetRedirectUri(googleCredentials.GetValue<string>("RedirectUri"));
                    e.AddScopes("profile", "openid");
                });
        });
        return builder;
    }

    public static OpenIddictBuilder ConfigureOpenIddictServer(this OpenIddictBuilder builder, IConfiguration configuration)
    {
        var gatewayDomain = configuration.GetValue<string>("GatewayDomain");
        builder.AddServer(options =>
        {
            options.SetIssuer(new Uri(gatewayDomain));

            options.SetTokenEndpointUris(new Uri(gatewayDomain + "/api/auth/connect/token"));
            options.SetAuthorizationEndpointUris(new Uri(gatewayDomain + "/api/auth/connect/authorize"));
            
            options.AllowAuthorizationCodeFlow();
            
            options.Configure(conf =>
            {
                conf.JsonWebKeySetEndpointUris.Add(
                     new Uri($"{gatewayDomain}/.well-known/jwks"/*, UriKind.Absolute*/));
                conf.JsonWebKeySetEndpointUris.Reverse(); //reverse default uri and mine
            });
            
            options.AllowRefreshTokenFlow();
            options.SetRefreshTokenLifetime(TimeSpan.FromDays(1));

            options.RegisterScopes(
                OpenIddictConstants.Scopes.OpenId,
                OpenIddictConstants.Scopes.OfflineAccess
            );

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
