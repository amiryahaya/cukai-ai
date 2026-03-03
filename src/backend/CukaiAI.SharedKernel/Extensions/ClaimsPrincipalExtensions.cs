using System.Security.Claims;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.SharedKernel.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Result<Guid> GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var userId)
            ? Result<Guid>.Success(userId)
            : DomainErrors.Auth.UserIdNotInToken();
    }
}
