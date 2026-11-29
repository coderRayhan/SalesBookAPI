using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Application.Features.Identity.AppUsers.Commands;
using Application.Features.Identity.AppUsers.Models;
using Domain.Constants;
using Domain.Entities.Identity;
using Domain.Shared;
using Infrastructure.Identity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity.Services;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IUserClaimsPrincipalFactory<ApplicationUser> userClaimsPrincipalFactory,
    IAuthorizationService authorizationService,
    IdentityContext identityContext) : IIdentityService
{
    public async Task<Result> AddToRolesAsync(string userId, List<string> roles, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user is null) return Result.Failure(Error.NotFound(nameof(user), "User not found"));

        var result = await userManager.AddToRolesAsync(user, roles);

        return result.Succeeded
            ? Result.Success()
            : Result.Failure(Error.Unauthorized(nameof(ErrorType.Unauthorized), string.Empty));
    }

    public async Task<Result> AuthorizeAsync(string userId, string policyName,
        CancellationToken cancellationToken = default)
    {
        var user = userManager.Users.SingleOrDefault(u => u.Id == userId);

        if (user is null) return Result.Failure(Error.NotFound(nameof(user), "User not found"));

        var principle = await userClaimsPrincipalFactory.CreateAsync(user);

        var result = await authorizationService.AuthorizeAsync(principle, policyName);

        return result.Succeeded
            ? Result.Success()
            : Result.Failure(Error.Unauthorized(nameof(ErrorType.Unauthorized), string.Empty));
    }

    public async Task<Result> ChangePasswordAsync(string userId, string oldPassword, string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await identityContext.Users
            .SingleOrDefaultAsync(e => e.Id == userId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            return Result.Failure(Error.Failure("User.Password", ErrorMessages.USER_NOT_FOUND));

        var identityResult = await userManager.ChangePasswordAsync(user, oldPassword, newPassword);

        return identityResult.ToApplicationResult();
    }

    // IdentityService.cs: replace your CreateUserAsync with this method.
// Extra usings: Application.Common.Constants (ShopRoles) and the namespace where Shop lives.

    public async Task<Result<string>> CreateUserAsync(CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.ShopName))
            return Result.Failure<string>(Error.Failure("User.Create", "Shop name is required."));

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
            UserName = command.UserName,
            Email = command.Email,
            FullName = command.FullName,
            IsActive = true, // the first user of a new shop must be active
            PhoneNumber = command.PhoneNumber,
            PhotoUrl = command.PhotoUrl,
            ShopId = shop.Id
        };

        var result = await userManager.CreateAsync(user, command.Password);
        if (!result.Succeeded)
            return result.ToApplicationResult(user.Id); // no commit -> shop insert is rolled back

        // 3) role: the creator of a shop is its Owner. command.Roles and command.IsActive are ignored here
        //    because this command is anonymous (self-registration), so the caller must not pick its own roles.
        var roleResult = await userManager.AddToRoleAsync(user, Roles.Owner);
        if (!roleResult.Succeeded)
            return roleResult.ToApplicationResult(user.Id); // no commit -> shop and user rolled back

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);

        return Result.Success(user.Id);
    }


    public async Task<Result> DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null) return Result.Failure(Error.NotFound(nameof(user), "User not found"));

        var result = await userManager.DeleteAsync(user);

        return result.Succeeded ? Result.Success() : Result.Failure(Error.Failure("User.Delete", "Delete user failed"));
    }

    public async Task<string?> GetUserNameAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.Users.FirstAsync(u => u.Id == userId, cancellationToken);

        return user.UserName;
    }

    public async Task<Result> IsInRoleAsync(string userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await userManager.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null) return Result.Failure(Error.NotFound(nameof(user), "User not found"));

        return await userManager.IsInRoleAsync(user, role)
            ? Result.Success()
            : Result.Failure(Error.Forbidden(nameof(ErrorType.Forbidden),
                "You have no permission to access the resource"));
    }

    public async Task<Result<AppUserModel>> GetUserAsync(
        string id,
        CancellationToken cancellation = default)
    {
        var user = await userManager.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id, cancellation);

        if (user is null)
            return Result.Failure<AppUserModel>(Error.Failure("User.Found", ErrorMessages.USER_NOT_FOUND));

        var appUser = new AppUserModel
        {
            Id = user.Id,
            FullName = user.FullName,
            IsActive = user.IsActive,
            PhotoUrl = user.PhotoUrl,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber
        };

        appUser.Roles = await userManager.GetRolesAsync(user);
        return Result.Success(appUser);
    }

    public async Task<Result> UpdateUserAsync(
        UpdateUserCommand command,
        CancellationToken cancellation = default)
    {
        // Begin a transaction to ensure atomicity
        await using var transaction = await identityContext.Database.BeginTransactionAsync(cancellation);

        try
        {
            // Find the user using UserManager
            var user = await userManager.FindByIdAsync(command.Id);
            if (user == null)
                return Result.Failure(Error.Failure("User.Update", ErrorMessages.USER_NOT_FOUND));

            // Update user properties
            user.UserName = command.UserName;
            user.Email = command.Email;
            user.FullName = command.FullName;
            user.IsActive = command.IsActive;
            user.PhoneNumber = command.PhoneNumber;

            // Update the user
            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result.Failure(Error.Failure("User.Update",
                    string.Join(", ", updateResult.Errors.Select(e => e.Description))));

            // Update roles (if specified)
            if (command.Roles?.Count > 0)
            {
                var roleUpdateResult = await UpdateUserRolesAsync(command.Roles, user, cancellation);
                if (!roleUpdateResult.IsSuccess)
                    return roleUpdateResult; // Rollback transaction if role update fails
            }

            // Commit the transaction
            await transaction.CommitAsync(cancellation);
            return Result.Success();
        }
        catch (Exception ex)
        {
            // Rollback the transaction in case of errors
            await transaction.RollbackAsync(cancellation);
            return Result.Failure(Error.Failure("User.Update", $"An error occurred: {ex.Message}"));
        }
    }

    private async Task<Result> UpdateUserRolesAsync(
        List<string> roles,
        ApplicationUser user,
        CancellationToken cancellation = default)
    {
        // Get current roles of the user
        var currentRoles = await userManager.GetRolesAsync(user);

        // Determine roles to remove and add
        var rolesToRemove = currentRoles.Except(roles).ToList();
        var rolesToAdd = roles.Except(currentRoles).ToList();

        // Remove roles
        if (rolesToRemove.Count > 0)
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                return Result.Failure(Error.Failure("User.UpdateRoles", $"Failed to remove roles: {errors}"));
            }
        }

        // Add roles
        if (rolesToAdd.Count > 0)
        {
            var addResult = await userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                return Result.Failure(Error.Failure("User.UpdateRoles", $"Failed to add roles: {errors}"));
            }
        }

        return Result.Success();
    }
}