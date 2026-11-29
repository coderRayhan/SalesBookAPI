namespace Infrastructure.Identity.Services;

public interface ITokenProviderService
{
    Task<(string AccessToken, int ExpiresInMinutes)> GenerateAccessTokenAsync(string userId);

    string GenerateRefreshToken();
}