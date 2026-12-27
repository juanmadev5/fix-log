using System.Globalization;
using System.Security.Claims;

namespace FixLog.Api.Security;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int Id
    {
        get
        {
            var userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new InvalidOperationException("The request has no authenticated user.");

            return int.Parse(userId, CultureInfo.InvariantCulture);
        }
    }
}
