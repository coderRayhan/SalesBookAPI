using Application.Features.Identity.Models;
using Domain.Entities.Identity;
using Infrastructure.Identity.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

public class IdentityContext : IdentityDbContext<ApplicationUser>
{
    public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Shop> Shops { get; set; }
    public DbSet<Otp> Otps { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("identity");

        builder.Entity<ApplicationUser>(entity => { entity.ToTable("Users"); });

        builder.Entity<IdentityRole>(entity => { entity.ToTable("Roles", "identity"); });

        builder.Entity<IdentityUserRole<string>>(entity => { entity.ToTable("UserRoles"); });

        builder.Entity<IdentityUserClaim<string>>(entity => { entity.ToTable("UserClaims"); });

        builder.Entity<IdentityUserLogin<string>>(entity => { entity.ToTable("UserLogins"); });

        builder.Entity<IdentityRoleClaim<string>>(entity => { entity.ToTable("RoleClaims"); });

        builder.Entity<IdentityUserToken<string>>(entity => { entity.ToTable("UserTokens"); });

        builder.Entity<Otp>(e =>
        {
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.Property(x => x.CodeHash).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.Phone, x.Created });
        });
    }
}