using Microsoft.AspNetCore.Http;

namespace Enrolly.Shared.Logging;

public static class HttpContextExtensions
{
    public const string ApplicantIdRouteKey = "applicantId";
    public static bool TryGetRouteGuid(this HttpContext httpContext, string key, out Guid value)
    {
        value = default;
        if (!httpContext.Request.RouteValues.TryGetValue(key, out var raw) || raw is null)
            return false;

        return Guid.TryParse(raw.ToString(), out value);
    }

    public static bool IsAuthenticated(this HttpContext httpContext) =>
        httpContext.User.Identity?.IsAuthenticated == true;
}