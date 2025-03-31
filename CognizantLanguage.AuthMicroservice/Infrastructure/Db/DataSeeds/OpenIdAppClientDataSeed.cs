using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;

namespace Infrastructure.Db.DataSeeds;

public class OpenIdAppClientDataSeed
{
    public static async Task Configure(IServiceProvider serviceProvider)
    {
        await ConfigureClient(serviceProvider);
        await ConfigureGoogle(serviceProvider);
    }

    private static async Task ConfigureClient(IServiceProvider serviceProvider)
    {
        var applicationManager = serviceProvider.GetRequiredService<IOpenIddictApplicationManager>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        var appClientConf = configuration.GetSection("ApplicationClient");

        var clientId = appClientConf.GetSection("ClientId").Value;
        var clientSecret = appClientConf.GetSection("ClientSecret").Value;
        var displayName = appClientConf.GetSection("DisplayName").Value;
        var redirectUri = appClientConf.GetSection("RedirectUri").Value;

        OpenIddictApplicationDescriptor appDescriptor = new()
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            ClientType = OpenIddictConstants.ClientTypes.Confidential,
            DisplayName = displayName,
            RedirectUris = { new Uri(redirectUri) },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,

                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.ResponseTypes.Token
            }
        };


        object? client = await applicationManager.FindByClientIdAsync(appDescriptor.ClientId, CancellationToken.None);
        if (client == null)
        {
            await applicationManager.CreateAsync(appDescriptor, CancellationToken.None);
        }
        else
        {
            await applicationManager.UpdateAsync(client, appDescriptor, CancellationToken.None);
        }
    }

    private static async Task ConfigureGoogle(IServiceProvider serviceProvider)
    {
        var applicationManager = serviceProvider.GetRequiredService<IOpenIddictApplicationManager>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        var appClientConf = configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Google");

        var clientId = appClientConf.GetSection("ClientId").Value;
        var clientSecret = appClientConf.GetSection("ClientSecret").Value;
        var displayName = appClientConf.GetSection("DisplayName").Value;
        var redirectUri = appClientConf.GetSection("RedirectUri").Value;

        OpenIddictApplicationDescriptor appDescriptor = new()
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            ClientType = OpenIddictConstants.ClientTypes.Confidential,
            DisplayName = displayName,
            RedirectUris = { new Uri(redirectUri) },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,

                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.ResponseTypes.Token
            }
        };



        object? client = await applicationManager.FindByClientIdAsync(appDescriptor.ClientId, CancellationToken.None);
        if (client == null)
        {
            await applicationManager.CreateAsync(appDescriptor, CancellationToken.None);
        }
        else
        {
            await applicationManager.UpdateAsync(client, appDescriptor, CancellationToken.None);
        }
    }
}
