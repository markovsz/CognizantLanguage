using AuthApi.Extensions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;
using static OpenIddict.Client.WebIntegration.OpenIddictClientWebIntegrationConstants;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOpenIddictApplicationManager _applicationManager;
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;

    public AuthController(IOpenIddictApplicationManager applicationManager, UserManager<User> userManager, IConfiguration configuration)
    {
        _applicationManager = applicationManager;
        _userManager = userManager;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [HttpGet("connect/authorize")]
    public async Task<IActionResult> Authorize()
    {
        var result = (await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme));
        var principal = result.Principal;
        if (principal is null || !principal.Claims.Any())
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = HttpContext.Request.GetEncodedUrl()
            };

            return Challenge(properties, new []{ Providers.Google });
        }

        //var identifier = principal.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        var identifier = principal.FindFirst("sub")!.Value;

        // Create the claims-based identity that will be used by OpenIddict to generate tokens.
        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        identity
            .AddClaim(new Claim(Claims.Subject, identifier)
            .SetDestinations(Destinations.AccessToken));

        return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

    }



    //[ValidateAntiForgeryToken]
    [HttpGet("callback/google")]
    [HttpPost("callback/google")]
    public async Task<IActionResult> Callback()
    {
        var result = await HttpContext.AuthenticateAsync(Providers.Google);

        var identity = new ClaimsIdentity(TokenValidationParameters.DefaultAuthenticationType);

        identity.AddClaim(new Claim(Claims.Subject, result.Principal.GetClaim(ClaimTypes.NameIdentifier)));
        identity.AddClaim(new Claim(Claims.Name, result.Principal.GetClaim(ClaimTypes.NameIdentifier)));

        foreach (var claim in identity.Claims)
        {
            claim.SetDestinations(Destinations.AccessToken);
        }

        var clientCredentials = _configuration.GetSection("ApplicationClient");

        string clientId = clientCredentials.GetValue<string>("ClientId");
        string redirectUri = clientCredentials.GetValue<string>("RedirectUri");

        var properties = new AuthenticationProperties

        {
            RedirectUri = redirectUri
        };

        var parameters = new Dictionary<string, StringValues>() {
            {"client_id", clientId},
            {"scope", "openid"},
            {"redirect_uri", redirectUri},
            {"response_type", "code"}
        };


        var res = Results.SignIn(new ClaimsPrincipal(identity), properties);
        await res.ExecuteAsync(HttpContext);


        return LocalRedirect("/api/auth/connect/authorize" + QueryString.Create(parameters));
    }


    [HttpGet("connect/token")]
    [HttpPost("connect/token")]
    public async Task<IActionResult> Token()
    {
        var authResult = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

        var identifier = authResult.Principal.FindFirst("sub")!.Value;

        var user = await _userManager.FindByNameAsync(identifier);
        if (user is null)
        {

            user = new User
            {
                UserName = identifier,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
                throw new InvalidOperationException(result.Errors.AsJson());

            var createdAccount = await _userManager.FindByIdAsync(user.Id.ToString());
            createdAccount.CreatedBy = user.Id;
            result = await _userManager.UpdateAsync(createdAccount);
            if (!result.Succeeded)
                throw new InvalidOperationException(result.Errors.AsJson());

            result = await _userManager.AddToRoleAsync(user, Enum.GetName(UserRole.User));
            if (!result.Succeeded)
                throw new InvalidOperationException(result.Errors.AsJson());
        }

        // Create the claims-based identity that will be used by OpenIddict to generate tokens.
        var identity = new ClaimsIdentity(authenticationType: TokenValidationParameters.DefaultAuthenticationType);

        // Import a few select claims from the identity stored in the local cookie.
        identity.AddClaim(new Claim(Claims.Subject, user.Id.ToString()).SetDestinations(Destinations.AccessToken));
        identity.AddClaim(new Claim(Claims.Name, user.Id.ToString()).SetDestinations(Destinations.AccessToken));
        identity.AddClaim(new Claim(Claims.PreferredUsername, user.Id.ToString()).SetDestinations(Destinations.AccessToken));
        identity.AddClaim(new Claim(Claims.Role, Enum.GetName(UserRole.User)).SetDestinations(Destinations.AccessToken));


        foreach (var claim in identity.Claims)
        {
            claim.SetDestinations(Destinations.AccessToken);
        }

        // Override the user claims present in the principal in case they
        // changed since the authorization code/refresh token was issued.
        //identity.SetClaim(Claims.Subject, result.Principal.GetClaim(ClaimTypes.NameIdentifier));
        //identity.AddClaim(new Claim(Claims.Subject, "123").SetDestinations(Destinations.AccessToken));
        //identity.SetDestinations(Destinations.AccessToken);

        /*
        identity.SetClaim(Claims.Subject, await _userManager.GetUserIdAsync(user))
            .SetClaim(Claims.Email, await _userManager.GetEmailAsync(user))
            .SetClaim(Claims.Name, await _userManager.GetUserNameAsync(user))
            .SetClaim(Claims.PreferredUsername, await _userManager.GetUserNameAsync(user))
            .SetClaims(Claims.Role, [..(await _userManager.GetRolesAsync(user))]);

        identity.SetDestinations(GetDestinations);
        */
        // Returning a SignInResult will ask OpenIddict to issue the appropriate access/identity tokens.
        return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpGet("callback/app")]
    [HttpPost("callback/app")]
    public IActionResult Clbk()
    {

        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,//"ExternalLogin",
            nameType: ClaimTypes.Name,
            roleType: ClaimTypes.Role);

        var res = Results.SignIn(new ClaimsPrincipal(identity), null);
        return Ok();
    }

}



/*
//[ServiceFilter(typeof(IsSecuredAttribute))]
[ValidateAntiForgeryToken]
[HttpGet("connect/authorize")]
[HttpPost("connect/authorize")]
public async Task<IActionResult> Authorize2()
{
    var request = HttpContext.GetOpenIddictServerRequest() ??
        throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

    var principal = (await HttpContext.AuthenticateAsync())?.Principal;

    var googleClientId = _configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Google").GetSection("ClientId").Value;
    var googleApp = await _applicationManager.FindByClientIdAsync(googleClientId);
    if (googleApp == null)
        throw new InvalidOperationException();

    var googleRedirectUris = await _applicationManager.GetRedirectUrisAsync(googleApp);

    if (principal is null)
    {
        var application = await _applicationManager.FindByClientIdAsync(request.ClientId);
        if (application == null)
            throw new InvalidOperationException();


        var googleParams = new Dictionary<string, StringValues>() {
            {"client_id", await _applicationManager.GetClientIdAsync(googleApp)},
            {"scope", "openid"},
            //{"redirect_uri", googleRedirectUris.FirstOrDefault()},
            {"response_type", "code"}
        };

        var googleProperties = new AuthenticationProperties
        {
            //RedirectUri = "https://localhost:7238/api/auth/connect/token?" + QueryString.Create(googleParams)
            RedirectUri = "https://localhost:7238/api/auth/connect/authorize?" + QueryString.Create(googleParams)
            //RedirectUri = Request.GetEncodedUrl()
        };

        return Challenge(googleProperties, Providers.Google);
    }


    var parameters = new Dictionary<string, StringValues>() {
        {"client_id", request.ClientId},
        {"scope", "openid"},
        {"redirect_uri", request.RedirectUri},
        {"response_type", "code"}
    };


    var identity = new ClaimsIdentity(
        authenticationType: TokenValidationParameters.DefaultAuthenticationType,
        nameType: Claims.Name,
        roleType: Claims.Role);

    // Import a few select claims from the identity stored in the local cookie.
    identity.AddClaim(new Claim(Claims.Subject, "subj"));
    identity.AddClaim(new Claim(Claims.Name, "namee").SetDestinations(Destinations.AccessToken));
    identity.AddClaim(new Claim(Claims.PreferredUsername, "prefuname").SetDestinations(Destinations.AccessToken));

    var properties = new AuthenticationProperties()
    {
        RedirectUri = googleRedirectUris.FirstOrDefault()
    };

    return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
}
*/

/*
[HttpGet("connect/rtr")]
[HttpPost("connect/rtr")]
public async Task<IActionResult> Rtr()
{
    var request = HttpContext.GetOpenIddictClientRequest();
    var principal = (await HttpContext.AuthenticateAsync())?.Principal;

    var identity = new ClaimsIdentity(
        authenticationType: "External",
        nameType: Claims.Name,
        roleType: Claims.Role);

    return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
}

[HttpGet("connect/token")]
//[HttpPost("connect/token")]
public async Task<IActionResult> Token()
{
    var request = HttpContext.GetOpenIddictClientRequest();
    var principal = (await HttpContext.AuthenticateAsync())?.Principal;

    var identity = new ClaimsIdentity(
        authenticationType: "External",
        nameType: Claims.Name,
        roleType: Claims.Role);

    identity.AddClaim(new Claim(Claims.Subject, "subj"));
    identity.AddClaim(new Claim(Claims.Name, "namee").SetDestinations(Destinations.AccessToken));
    identity.AddClaim(new Claim(Claims.PreferredUsername, "prefuname").SetDestinations(Destinations.AccessToken));

    var properties = new AuthenticationProperties()
    {
        RedirectUri = ""
    };

    return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
}
*/


/*
[HttpGet("connect/authorize")]
[HttpPost("connect/authorize")]
[IgnoreAntiforgeryToken]
public async Task<IActionResult> Authorize()
{
    var request = HttpContext.GetOpenIddictServerRequest() ??
        throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

    var result = await HttpContext.AuthenticateAsync();
    if (result == null || !result.Succeeded || request.HasPromptValue(PromptValues.Login) ||
       (request.MaxAge != null && result.Properties?.IssuedUtc != null &&
        DateTimeOffset.UtcNow - result.Properties.IssuedUtc > TimeSpan.FromSeconds(request.MaxAge.Value)))
    {
        // If the client application requested promptless authentication,
        // return an error indicating that the user is not logged in.
        if (request.HasPromptValue(PromptValues.None))
        {
            return Forbid(
                authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                properties: new AuthenticationProperties(new Dictionary<string, string>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.LoginRequired,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user is not logged in."
                }));
        }

        // To avoid endless login -> authorization redirects, the prompt=login flag
        // is removed from the authorization request payload before redirecting the user.
        var prompt = string.Join(" ", request.GetPromptValues().Remove(PromptValues.Login));

        var parameters = Request.HasFormContentType ?
            Request.Form.Where(parameter => parameter.Key != Parameters.Prompt).ToList() :
            Request.Query.Where(parameter => parameter.Key != Parameters.Prompt).ToList();

        parameters.Add(KeyValuePair.Create(Parameters.Prompt, new StringValues(prompt)));

        // For scenarios where the default challenge handler configured in the ASP.NET Core
        // authentication options shouldn't be used, a specific scheme can be specified here.
        return Challenge(new AuthenticationProperties
        {
            RedirectUri = Request.PathBase + Request.Path + QueryString.Create(parameters)
        });
    }

    // Retrieve the profile of the logged in user.
    var user = await _userManager.GetUserAsync(result.Principal) ??
        throw new InvalidOperationException("The user details cannot be retrieved.");

    // Retrieve the application details from the database.
    var application = await _applicationManager.FindByClientIdAsync(request.ClientId) ??
        throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

    // Retrieve the permanent authorizations associated with the user and the calling client application.
    var authorizations = await _authorizationManager.FindAsync(
        subject: await _userManager.GetUserIdAsync(user),
        client: await _applicationManager.GetIdAsync(application),
        status: Statuses.Valid,
        type: AuthorizationTypes.Permanent,
        scopes: request.GetScopes()).ToListAsync();

    switch (await _applicationManager.GetConsentTypeAsync(application))
    {
        // If the consent is external (e.g when authorizations are granted by a sysadmin),
        // immediately return an error if no authorization can be found in the database.
        case ConsentTypes.External when authorizations.Count is 0:
            return Forbid(
                authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                properties: new AuthenticationProperties(new Dictionary<string, string>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.ConsentRequired,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The logged in user is not allowed to access this client application."
                }));

        // If the consent is implicit or if an authorization was found,
        // return an authorization response without displaying the consent form.
        case ConsentTypes.External when authorizations.Count is not 0:
            // Create the claims-based identity that will be used by OpenIddict to generate tokens.
            var identity = new ClaimsIdentity(
                authenticationType: TokenValidationParameters.DefaultAuthenticationType,
                nameType: Claims.Name,
                roleType: Claims.Role);

            // Add the claims that will be persisted in the tokens.
            identity.SetClaim(Claims.Subject, await _userManager.GetUserIdAsync(user))
            .SetClaim(Claims.Email, await _userManager.GetEmailAsync(user))
                    .SetClaim(Claims.Name, await _userManager.GetUserNameAsync(user))
                    .SetClaim(Claims.PreferredUsername, await _userManager.GetUserNameAsync(user))
                    .SetClaims(Claims.Role, [..(await _userManager.GetRolesAsync(user))]);

            // Note: in this sample, the granted scopes match the requested scope
            // but you may want to allow the user to uncheck specific scopes.
            // For that, simply restrict the list of scopes before calling SetScopes.
            identity.SetScopes(request.GetScopes());
            identity.SetResources(await _scopeManager.ListResourcesAsync(identity.GetScopes()).ToListAsync());

            // Automatically create a permanent authorization to avoid requiring explicit consent
            // for future authorization or token requests containing the same scopes.
            var authorization = authorizations.LastOrDefault();
            authorization ??= await _authorizationManager.CreateAsync(
                identity: identity,
                subject: await _userManager.GetUserIdAsync(user),
                client: await _applicationManager.GetIdAsync(application),
                type: AuthorizationTypes.Permanent,
                scopes: identity.GetScopes());

            identity.SetAuthorizationId(await _authorizationManager.GetIdAsync(authorization));
            identity.SetDestinations(GetDestinations);

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }
}

*/



/*
var request = HttpContext.GetOpenIddictServerRequest() ??
    throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

var principal = (await HttpContext.AuthenticateAsync())?.Principal;

var googleClientId = _configuration.GetSection("OAuth2").GetSection("Credentials").GetSection("Google").GetSection("ClientId").Value;
var googleApp = await _applicationManager.FindByClientIdAsync(googleClientId);
if (googleApp == null)
    throw new InvalidOperationException();

var googleRedirectUris = await _applicationManager.GetRedirectUrisAsync(googleApp);

if (principal is null)
{
    var application = await _applicationManager.FindByClientIdAsync(request.ClientId);
    if (application == null)
        throw new InvalidOperationException();


    var googleParams = new Dictionary<string, StringValues>() {
        {"client_id", await _applicationManager.GetClientIdAsync(googleApp)},
        {"scope", "openid"},
        //{"redirect_uri", googleRedirectUris.FirstOrDefault()},
        {"response_type", "code"}
    };

    var googleProperties = new AuthenticationProperties
    {
        //RedirectUri = "https://localhost:7238/api/auth/connect/token?" + QueryString.Create(googleParams)
        RedirectUri = "https://localhost:7238/api/auth/connect/authorize?" + QueryString.Create(googleParams)
        //RedirectUri = Request.GetEncodedUrl()
    };

    return Challenge(googleProperties, Providers.Google);
}

/*
var parameters = new Dictionary<string, StringValues>() {
    {"client_id", request.ClientId},
    {"scope", "openid"},
    {"redirect_uri", request.RedirectUri},
    {"response_type", "code"}
};
/

var identity = new ClaimsIdentity(
    authenticationType: TokenValidationParameters.DefaultAuthenticationType,
    nameType: Claims.Name,
    roleType: Claims.Role);

// Import a few select claims from the identity stored in the local cookie.
identity.AddClaim(new Claim(Claims.Subject, "subj"));
identity.AddClaim(new Claim(Claims.Name, "namee").SetDestinations(Destinations.AccessToken));
identity.AddClaim(new Claim(Claims.PreferredUsername, "prefuname").SetDestinations(Destinations.AccessToken));

var properties = new AuthenticationProperties()
{
    RedirectUri = googleRedirectUris.FirstOrDefault()
};

return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
*/


/*
var identity = new ClaimsIdentity(
    authenticationType: "ExternalLogin",
    nameType: ClaimTypes.Name,
    roleType: ClaimTypes.Role);

identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, result.Principal!.FindFirst("sub")!.Value));


var clientCredentials = _configuration.GetSection("ApplicationClient");

string redirectUri = clientCredentials.GetValue<string>("RedirectUri");

var properties = new AuthenticationProperties

{
    RedirectUri = redirectUri
    //RedirectUri = result.Properties!.RedirectUri
};

// For scenarios where the default sign-in handler configured in the ASP.NET Core
// authentication options shouldn't be used, a specific scheme can be specified here.
return SignIn(new ClaimsPrincipal(identity), properties);
*/