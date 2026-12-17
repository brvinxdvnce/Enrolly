using Enrolly.Accounts.Application.Authorization.Requirements;
using Enrolly.Accounts.Presentation.Extensions;
using Enrolly.Shared.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Enrolly.Accounts.Presentation.EndpointFilters;

public class OwnerOrManagerEditAccessFilter : IAsyncActionFilter
{
    private const string ApplicantIdRouteKey = "applicantId";
    private readonly IAuthorizationService _authorizationService;
    private readonly ILogger<OwnerOrManagerEditAccessFilter> _logger;

    public OwnerOrManagerEditAccessFilter(IAuthorizationService authorizationService, ILogger<OwnerOrManagerEditAccessFilter> logger)
    {
        _authorizationService = authorizationService;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (!context.HttpContext.TryGetRouteGuid(ApplicantIdRouteKey,  out var applicantId))
        {
            context.Result = new BadRequestResult();
            return;
        }

        var authResult = await _authorizationService.AuthorizeAsync(
            context.HttpContext.User,
            applicantId,
            new OwnerOrManagerEditRequirement()
            );

        if (!authResult.Succeeded)
        {
            if (!context.HttpContext.IsAuthenticated())
                context.Result = new UnauthorizedResult();
            else context.Result = new ForbidResult();

            return;
        }
        
        await next();
    }
}