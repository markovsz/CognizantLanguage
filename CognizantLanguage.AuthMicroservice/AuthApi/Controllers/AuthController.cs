using Application.Abstractions;
using AuthApi.Extensions;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Extensions;
using Microsoft.AspNetCore;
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
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;

    public AuthController(IAuthService authService, UserManager<User> userManager, IConfiguration configuration)
    {
        _authService = authService;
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

        var identifier = principal.FindFirst("sub")!.Value;

        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        identity
            .AddClaim(new Claim(Claims.Subject, identifier)
            .SetDestinations(Destinations.AccessToken));

        identity.SetScopes(principal.GetScopes());

        identity.AddClaim(new Claim(Claims.Subject, result.Principal.GetClaim(Claims.Subject)));
        identity.AddClaim(new Claim(Claims.Name, result.Principal.GetClaim(Claims.Name)));
        identity.AddClaim(new Claim(Claims.Picture, result.Principal.GetClaim(Claims.Picture)));
        identity.AddClaim(new Claim("identity_provider", result.Principal.GetClaim("identity_provider")));
        return SignIn(new ClaimsPrincipal(identity), properties: null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

    }

    [HttpPost("reddit/connect/authorize")]
    public async Task<IActionResult> AuthorizeReddit()
    {
        var tokensPair = await _authService.GetRedditTokensAsync();
        return Ok(tokensPair);
    }

    //[ValidateAntiForgeryToken]
    [HttpGet("callback/google")]
    [HttpPost("callback/google")]
    public async Task<IActionResult> Callback()
    {
        var result = await HttpContext.AuthenticateAsync(Providers.Google);

        var identity = new ClaimsIdentity(TokenValidationParameters.DefaultAuthenticationType);

        identity.AddClaim(new Claim(Claims.Subject, result.Principal.GetClaim(ClaimTypes.NameIdentifier)));
        identity.AddClaim(new Claim(Claims.Name, result.Principal.GetClaim(ClaimTypes.Name)));
        identity.AddClaim(new Claim(Claims.Picture, result.Principal.GetClaim(Claims.Picture)));
        identity.AddClaim(new Claim("identity_provider", Providers.Google));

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
            {"scope", "openid offline_access"},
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
        var request = HttpContext.GetOpenIddictServerRequest();

        var identifier = authResult.Principal.FindFirst(Claims.Subject)?.Value;
        var userName = authResult.Principal.FindFirst(Claims.Name)?.Value;
        var picture = authResult.Principal.FindFirst(Claims.Picture)?.Value;
        var provider = authResult.Principal.FindFirst("identity_provider")?.Value;

        User user = null;
        if (request.IsRefreshTokenGrantType())
        {
            user = await _userManager.FindByIdAsync(identifier);
        }
        else if (request.IsAuthorizationCodeGrantType())
        {
            if (provider is null)
                throw new InvalidOperationException("provider is invalid");
            user = await _userManager.FindByExternalUserIdAsync(provider, identifier);
        }

        if (user is null)
        {

            user = new User
            {
                ExternalIdentityProvider = provider,
                ExternalUserId = identifier,
                UserName = userName,
                Picture = picture,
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

        identity.SetScopes(new[] { "openid", "offline_access" });

        // Import a few select claims from the identity stored in the local cookie.
        identity.AddClaim(new Claim(Claims.Subject, user.Id.ToString()).SetDestinations(Destinations.AccessToken, Destinations.IdentityToken));
        identity.AddClaim(new Claim(Claims.Name, user.UserName).SetDestinations(Destinations.AccessToken, Destinations.IdentityToken));
        identity.AddClaim(new Claim(Claims.PreferredUsername, user.Id.ToString()).SetDestinations(Destinations.AccessToken));
        identity.AddClaim(new Claim(Claims.Role, Enum.GetName(UserRole.User)).SetDestinations(Destinations.AccessToken));


        identity.AddClaim(new Claim(Claims.Picture, picture).SetDestinations(Destinations.IdentityToken));
        foreach (var claim in identity.Claims)
        {
            claim.SetDestinations(Destinations.AccessToken);
        }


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
