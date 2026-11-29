using Application.Features.Identity.Models;
using Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.Model;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? PhotoUrl { get; set; }
    public Guid? ShopId { get; set; }
    public Shop Shop { get; set; } = null!;
    public string DeviceId { get; set; } = string.Empty;
    public IList<RefreshToken> RefreshTokens { get; private set; } = [];
}