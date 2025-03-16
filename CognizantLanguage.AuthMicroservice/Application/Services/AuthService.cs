using OpenIddict.Abstractions;

namespace Application.Services;

public class AuthService
{
    private readonly IOpenIddictApplicationManager _applicationManager;

    public AuthService(
        IOpenIddictApplicationManager applicationManager)
    {
        _applicationManager = applicationManager;
    }
}
