using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ResourcesApi.Filters;

public class ExtractUserIdFilter : IActionFilter
{
    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var action = context.RouteData.Values["action"];
        var controller = context.RouteData.Values["controller"];
        var userIdClaim = context.HttpContext.User.Claims
            .Where(c => c.Type.Equals(ClaimTypes.NameIdentifier))
            .FirstOrDefault();
        if (userIdClaim is null)
            throw new InvalidOperationException("there is no userId's claim");
        Guid userId;
        if (!Guid.TryParse(userIdClaim.Value, out userId))
            throw new InvalidOperationException("invalid userId claim");
        context.ActionArguments.Add("userId", userId);
    }
}