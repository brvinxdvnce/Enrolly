using System.ComponentModel.DataAnnotations;
using Enrolly.Accounts.Domain.Entities;
using Enrolly.Accounts.Presentation.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Enrolly.Accounts.Presentation.Endpoints;

public static class RegisterEndpoint
{
    private static readonly EmailAddressAttribute _emailAddressAttribute = new();

    public static void Map(IEndpointRouteBuilder routeGroup)
    {
        routeGroup.MapPost("/register", async Task<Results<Ok, ValidationProblem>>
            (
                [FromBody] UserRegisterRequestDto registration,
                HttpContext context,
                [FromServices] IServiceProvider sp) =>
        {
            var userManager = sp.GetRequiredService<UserManager<User>>();
            var userStore = sp.GetRequiredService<IUserStore<User>>();
            var emailStore = (IUserEmailStore<User>)userStore;

            if (!userManager.SupportsUserEmail)
                throw new NotSupportedException($"{nameof(CustomIdentityApiEndpoints.MapCustomIdentityApiUsingJwt)} requires a user store with email support.");

            if (string.IsNullOrEmpty(registration.Email) || !_emailAddressAttribute.IsValid(registration.Email))
                return CreateValidationProblem(IdentityResult.Failed(userManager.ErrorDescriber.InvalidEmail(registration.Email)));

            var user = new User();

            await userStore.SetUserNameAsync(user, registration.UserName ?? registration.Email, CancellationToken.None);
            await emailStore.SetEmailAsync(user, registration.Email, CancellationToken.None);
            user.PhoneNumber = registration.PhoneNumber;
            user.EmailConfirmed = true;

            var result = await userManager.CreateAsync(user, registration.Password!);

            if (!result.Succeeded)
                return CreateValidationProblem(result);

            /*await SendConfirmationEmailAsync(user, userManager, context, email);*/
            return TypedResults.Ok();
        });
    }

    private static ValidationProblem CreateValidationProblem(IdentityResult result)
    {
        var errors = result.Errors
            .GroupBy(e => e.Code)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
        return TypedResults.ValidationProblem(errors);
    }
}