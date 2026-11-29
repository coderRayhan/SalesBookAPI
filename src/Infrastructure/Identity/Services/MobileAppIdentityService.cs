using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Application.Features.Identity.AppUsers.Commands;
using Application.Features.Identity.Auth.Models;
using Application.Features.Identity.Models;
using Domain.Constants;
using Domain.Entities.Identity;
using Domain.Shared;
using Infrastructure.Identity.Model;
using Infrastructure.Identity.OptionsSetup;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Identity.Services;

public sealed class MobileAppIdentityService(
    UserManager<ApplicationUser> userManager,
    IdentityContext identityContext,
    ITokenProviderService tokenProvider,
    IOptionsSnapshot<JwtOptions> jwtOptions)
    : IMobileAppIdentityService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<Result> ChangeDeviceIdAsync(string userId, string deviceId,
        CancellationToken cancellationToken = default)
    {
        var user = await identityContext.Users
            .SingleOrDefaultAsync(e => e.Id == userId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            return Result.Failure(Error.Failure("User.Password", ErrorMessages.USER_NOT_FOUND));

        var ownsTransaction = identityContext.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction
            ? await identityContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var identityResult = await userManager.ChangePasswordAsync(
            user,
            user.DeviceId,
            deviceId);

        if (identityResult.Succeeded)
        {
            user.DeviceId = deviceId;
            await identityContext.SaveChangesAsync(cancellationToken);
        }

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);

        return identityResult.ToApplicationResult();
    }

    public async Task<Result<AuthenticatedResponse>> CreateUserAsync(CreateMobileAppUserCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.ShopName))
            return Result.Failure<AuthenticatedResponse>(Error.Failure("User.Create", "Shop name is required."));

        // Open our own transaction unless a pipeline behavior already opened one.
        // If one is already open, that behavior MUST roll back when this returns a failed Result,
        // otherwise the Shop row saved below would stay committed.
        var ownsTransaction = identityContext.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction
            ? await identityContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        // 1) shop
        var shop = new Shop
        {
            Name = command.ShopName.Trim(),
            Phone = command.PhoneNumber
        };
        identityContext.Shops.Add(shop);
        await identityContext.SaveChangesAsync(cancellationToken);

        // 2) user, linked to the new shop
        var user = new ApplicationUser
        {
            UserName = command.PhoneNumber,
            FullName = command.FullName,
            IsActive = true, // the first user of a new shop must be active
            PhoneNumber = command.PhoneNumber,
            ShopId = shop.Id,
            DeviceId = command.DeviceId
        };

        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
            return result.ToApplicationResult<AuthenticatedResponse>(null); // no commit -> shop insert is rolled back

        // 3) role: the creator of a shop is its Owner. command.Roles and command.IsActive are ignored here
        //    because this command is anonymous (self-registration), so the caller must not pick its own roles.
        var roleResult = await userManager.AddToRoleAsync(user, Roles.Owner);
        if (!roleResult.Succeeded)
            return result.ToApplicationResult<AuthenticatedResponse>(null); // no commit -> shop and user rolled back

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);


        return await GetToken(user, cancellationToken);
    }

    private async Task<Result<AuthenticatedResponse>> GetToken(ApplicationUser user,
        CancellationToken cancellationToken = default)
    {
        var (accessToken, expiresInMinute) = await tokenProvider.GenerateAccessTokenAsync(user.Id);

        var authResponse = new AuthenticatedResponse
        {
            AccessToken = accessToken,
            ExpiresInMinutes = expiresInMinute
        };

        var lastRefreshToken =
            await identityContext.RefreshTokens.FirstOrDefaultAsync(x => x.ApplicationUserId == user.Id,
                cancellationToken);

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

        identityContext.RefreshTokens.Add(refreshToken);
        await identityContext.SaveChangesAsync(cancellationToken);

        return !string.IsNullOrEmpty(accessToken)
            ? Result.Success(authResponse)
            : Result.Failure<AuthenticatedResponse>(Error.NotFound(nameof(user),
                ErrorMessages.USER_NOT_FOUND));
    }
}