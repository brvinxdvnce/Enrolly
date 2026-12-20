using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Enrolly.Accounts.Application.Services.Interfaces;
using Enrolly.Accounts.Domain.Entities;
using Enrolly.Accounts.Presentation.DTOs;
using Enrolly.Shared.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Enrolly.Accounts.Presentation.Endpoints;

public static class RefreshEndpoint
{
    public static void Map(IEndpointRouteBuilder routeGroup)
    {
        routeGroup.MapPost("/refresh", async Task<IResult>(
                [FromBody] RefreshTokenRequestDto refreshRequest,
                UserManager<User> userManager,
                IJwtProvider jwtProvider,
                IOptions<JwtSettings> _jwtSettings) =>
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            var jwtSettings = _jwtSettings.Value;
            string userId = "";

            if (!jwtHandler.CanReadToken(refreshRequest.AccessToken))
                return TypedResults.Unauthorized();

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwtSettings.Issuer,
                ValidateIssuer = true,
                ValidAudience = jwtSettings.Audience,
                ValidateAudience = true,
                ValidateLifetime = false,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecurityKey))
            };

            try
            {
                var claimsPrincipal = jwtHandler.ValidateToken(
                    refreshRequest.AccessToken,
                    tokenValidationParameters, out _);

                userId = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception();
            }
            catch (Exception ex)
            {
                return TypedResults.Unauthorized();
            }

            if (string.IsNullOrEmpty(userId))
                return TypedResults.Unauthorized();

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
                return TypedResults.NotFound();

            if (await userManager.GetAuthenticationTokenAsync(
                    user, jwtSettings.Issuer, "RefreshToken")
                != refreshRequest.RefreshToken)
                return TypedResults.Unauthorized();

            var newAccessToken = await jwtProvider.GenerateToken(user);

            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            await userManager.SetAuthenticationTokenAsync(
                user,
                jwtSettings.Issuer,
                "RefreshToken",
                newRefreshToken);

            return TypedResults.Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        });
    }
}