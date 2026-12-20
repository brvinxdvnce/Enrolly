namespace Enrolly.Accounts.Presentation.Endpoints;

public static class CustomIdentityApiEndpoints
{
    public static IEndpointConventionBuilder MapCustomIdentityApiUsingJwt<TUser>(
        this IEndpointRouteBuilder endpoints)
        where TUser : class, new()
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var routeGroup = endpoints.MapGroup("");

        RegisterEndpoint.Map(routeGroup);
        LoginEndpoint.Map(routeGroup);
        RefreshEndpoint.Map(routeGroup);

        return routeGroup;
    }
}