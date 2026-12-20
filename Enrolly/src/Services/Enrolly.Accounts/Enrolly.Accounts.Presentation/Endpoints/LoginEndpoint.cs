using System.Security.Cryptography;
using Enrolly.Accounts.Application.Services.Interfaces;
using Enrolly.Accounts.Domain.Entities;
using Enrolly.Accounts.Presentation.DTOs;
using Enrolly.Shared.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Enrolly.Accounts.Presentation.Endpoints;

public static class LoginEndpoint
{
    public static void Map(IEndpointRouteBuilder routeGroup)
    {
        routeGroup.MapPost("/login", async Task<IResult>
            ([FromBody] LoginRequestDto login,
                UserManager<User> userManager,
                IOptions<JwtSettings> JwtSettings,
                IJwtProvider jwtProvider,
                HttpContext httpContext) =>
        {
            var jwtSettings = JwtSettings.Value;

            var user = await userManager.FindByEmailAsync(login.Email);

            if (user is null || !await userManager.CheckPasswordAsync(user, login.Password))
                return TypedResults.Problem("Invalid credentials", statusCode: StatusCodes.Status401Unauthorized);

            var newAccessToken = await jwtProvider.GenerateToken(user);

            var userRoles = await userManager.GetRolesAsync(user);

            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            await userManager.SetAuthenticationTokenAsync(
                user,
                jwtSettings.Issuer,
                "RefreshToken",
                newRefreshToken);

            httpContext.Response.Cookies.Append("access-token", newAccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(jwtSettings.ExpiresInHours),
                Path = "/"
            });

            httpContext.Response.Cookies.Append("refresh-token", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(jwtSettings.RefreshExpiresInHours),
                Path = "/"
            });

            return TypedResults.Ok(new
            {
                userId = user.Id,
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        });
    }
}