using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common.Abstractions;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Application.Features.Identity.Auth.Models;
using Application.Features.Identity.Models;
using Domain.Shared;
using Infrastructure.Identity.Model;
using Infrastructure.Identity.OptionsSetup;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity.Services;

internal sealed class MobileAppAuthService(
    UserManager<ApplicationUser> userManager,
    ITokenProviderService tokenProvider,
    IdentityContext context,
    IOptionsSnapshot<JwtOptions> jwtOptions,
    IOtpService otpService) : IMobileAppAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<Result<AuthenticatedResponse>> PasswordLessLogin(string username,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByNameAsync(username)
                   ?? await userManager.FindByEmailAsync(username);

        if (user is null)
            return Result.Failure<AuthenticatedResponse>(Error.NotFound(nameof(user), ErrorMessages.USER_NOT_FOUND));

        if (user is { IsActive: false })
            return Result.Failure<AuthenticatedResponse>(Error.Validation(nameof(user), ErrorMessages.USER_INACTIVE));

        // var result = await userManager.CheckPasswordAsync(user, password);
        //
        // if (!result)
        //     return Result.Failure<AuthenticatedResponse>(Error.NotFound(nameof(user),
        //         ErrorMessages.WRONG_USERNAME_PASSWORD));

        var (accessToken, expiresInMinute) = await tokenProvider.GenerateAccessTokenAsync(user.Id);

        var authResponse = new AuthenticatedResponse
        {
            AccessToken = accessToken,
            ExpiresInMinutes = expiresInMinute
        };

        var lastRefreshToken =
            await context.RefreshTokens.FirstOrDefaultAsync(x => x.ApplicationUserId == user.Id, cancellationToken);

        if (lastRefreshToken is { IsActive: true })
        {
            authResponse.RefreshToken = lastRefreshToken.Token;
            authResponse.RefreshTokenExpiresOn = lastRefreshToken.Expires;

            return Result.Success(authResponse);
        }

        var refreshToken = new RefreshToken
        {
            Token = tokenProvider.GenerateRefreshToken(),
            Expires = DateTime.Now.AddDays(_jwtOptions.RefreshTokenExpires),
            ApplicationUserId = user.Id
        };

        authResponse.RefreshToken = refreshToken.Token;
        authResponse.RefreshTokenExpiresOn = refreshToken.Expires;

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync(cancellationToken);

        return !string.IsNullOrEmpty(accessToken)
            ? Result.Success(authResponse)
            : Result.Failure<AuthenticatedResponse>(Error.NotFound(nameof(user),
                ErrorMessages.USER_NOT_FOUND));
    }

    public async Task<Result<AuthenticatedResponse?>> VerifyOtpAsync(string phoneNumber, string code,
        CancellationToken cancellationToken = default)
    {
        // var phone = Normalize(phoneNumber);
        // if (phone.Length == 0)
        //     return InvalidOtp<AuthenticatedResponse?>();

        var user = await userManager.FindByNameAsync(phoneNumber);

        // No account yet: validate WITHOUT spending the code, so RegisterAsync can verify it again.
        // Wrong guesses still count against the attempt limit.
        if (user is null)
            return await otpService.CheckAsync(phoneNumber, code, cancellationToken)
                ? Result.Success<AuthenticatedResponse?>(null)
                : InvalidOtp<AuthenticatedResponse?>();

        if (!user.IsActive)
            return Result.Failure<AuthenticatedResponse>(Error.Validation("User", ErrorMessages.USER_INACTIVE))!;

        if (!await otpService.VerifyAsync(phoneNumber, code, cancellationToken))
            return InvalidOtp<AuthenticatedResponse?>();

        // The code reached this number, so it is proven to belong to the user.
        if (!user.PhoneNumberConfirmed && user.PhoneNumber == phoneNumber)
        {
            user.PhoneNumberConfirmed = true;
            await userManager.UpdateAsync(user);
        }

        var (accessToken, expiresInMinute) = await tokenProvider.GenerateAccessTokenAsync(user.Id);

        var authResponse = new AuthenticatedResponse
        {
            AccessToken = accessToken,
            ExpiresInMinutes = expiresInMinute
        };

        var lastRefreshToken =
            await context.RefreshTokens.FirstOrDefaultAsync(x => x.ApplicationUserId == user.Id, cancellationToken);

        if (lastRefreshToken is { IsActive: true })
        {
            authResponse.RefreshToken = lastRefreshToken.Token;
            authResponse.RefreshTokenExpiresOn = lastRefreshToken.Expires;

            return Result.Success(authResponse);
        }

        var refreshToken = new RefreshToken
        {
            Token = tokenProvider.GenerateRefreshToken(),
            Expires = DateTime.Now.AddDays(_jwtOptions.RefreshTokenExpires),
            ApplicationUserId = user.Id
        };

        authResponse.RefreshToken = refreshToken.Token;
        authResponse.RefreshTokenExpiresOn = refreshToken.Expires;

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(authResponse);
    }

    private Result<ClaimsPrincipal> GetClaimsPrincipleFromJwtToken(string jwtToken)
    {
        try
        {
            TokenValidationParameters tokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtOptions.Issuer,
                ValidAudience = _jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principle = tokenHandler.ValidateToken(jwtToken, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
                return Result.Failure<ClaimsPrincipal>(Error.Validation("Token", ErrorMessages.INVALID_TOKEN));

            return principle;
        }
        catch (Exception e)
        {
            return Result.Failure<ClaimsPrincipal>(Error.Validation("Token", ErrorMessages.INVALID_TOKEN));
        }
    }

    private static Result<T> InvalidOtp<T>()
    {
        return Result.Failure<T>(Error.Validation("Otp", ErrorMessages.INVALID_OTP));
    }
}