using Enrolly.Admissions.Infrastructure.EndpointFilters;

namespace Enrolly.Admissions.Presentation.Extensions;

public static class AuthorizationExtensions
{
    public static RouteHandlerBuilder RequireAdmissionEditAccess(this RouteHandlerBuilder builder) => builder.AddEndpointFilter<AdmissionEditOwnerOrManagerAccessFilter>();
}