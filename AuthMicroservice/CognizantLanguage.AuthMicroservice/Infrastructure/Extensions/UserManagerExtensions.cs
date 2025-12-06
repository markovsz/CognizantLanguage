using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Extensions;

public static class UserManagerExtensions
{
    public static async Task<T> FindByExternalUserIdAsync<T>(this UserManager<T> userManager, string identityProvider, string userId) where T : User
    {
        return await userManager?.Users?
            .FirstOrDefaultAsync(e => e.ExternalIdentityProvider == identityProvider && e.ExternalUserId == userId);
    }
}
