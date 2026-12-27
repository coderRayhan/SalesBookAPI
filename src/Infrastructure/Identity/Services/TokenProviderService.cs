using Infrastructure.Identity.Model;
using Infrastructure.Identity.OptionsSetup;
using Infrastructure.Identity.Permissions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Identity.Services;

internal sealed class TokenProviderService(
    IOptionsSnapshot<JwtOptions> jwtOptions,
    UserManager<ApplicationUser> userManager,
    IdentityContext context,
    RoleManager<IdentityRole> roleManager) : ITokenProviderService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<(string AccessToken, int ExpiresInMinutes)> GenerateAccessTokenAsync(string userId)
    {
        var user = await context.Users
            .AsNoTracking()
            .Include(u => u.Shop)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
            throw new UnauthorizedAccessException("User not found");

        var roles = await userManager.GetRolesAsync(user!);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user!.Id),
            // new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("username", user.UserName!),
            new("fullName", user.FullName),
            new("ip", GetIpAddress()),
            //new("deviceId", user.DeviceId)
        };

        if (user.ShopId is { } shopId && shopId != Guid.Empty)
        {
            claims.Add(new Claim("shopId", shopId.ToString().ToUpper()));
            claims.Add(new("shopName", user.Shop is null ? "" : user.Shop.Name));
        }

        if (!string.IsNullOrEmpty(user.DeviceId))
            claims.Add(new Claim("deviceId", user.DeviceId));

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        foreach (var roleName in roles)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role is null) continue;

            var roleClaims = await roleManager.GetClaimsAsync(role);
            claims.AddRange(roleClaims.Where(c => c.Type == CustomClaimTypes.Permission));
        }

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var accessToken = new JwtSecurityToken(
            _jwtOptions.Issuer,
            _jwtOptions.Audience,
            claims,
            null,
            DateTime.Now.AddMinutes(_jwtOptions.DurationInMinutes),
            signingCredentials);

        var tokenValue = new JwtSecurityTokenHandler().WriteToken(accessToken);

        return (tokenValue, _jwtOptions.DurationInMinutes);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];

        using var rng = RandomNumberGenerator.Create();

        rng.GetBytes(randomNumber);

        return Convert.ToBase64String(randomNumber);
    }

    private static string GetIpAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString();
        return string.Empty;
    }
}