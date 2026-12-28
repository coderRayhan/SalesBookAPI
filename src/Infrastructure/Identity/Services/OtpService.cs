using System.Security.Cryptography;
using System.Text;
using Application.Common.Abstractions;
using Application.Common.Models;
using Domain.Entities.Identity;
using Domain.Shared;
using Infrastructure.Identity.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Identity.Services;

public sealed class OtpService(
    IdentityContext context,
    UserManager<ApplicationUser> userManager,
    ISmsSender sms,
    IConfiguration cfg,
    TimeProvider clock) : IOtpService
{
    private const int MaxAttempts = 5;

    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public async Task<Result> RequestAsync(string phone, CancellationToken ct = default)
    {
        // if (userManager.Users.Any(e => e.UserName == phone))
        //     return Result.Failure(Error.Validation(nameof(phone), ErrorMessages.PHONE_ALREADY_EXISTS));
        var now = clock.GetUtcNow().UtcDateTime;

        var recent = await context.Otps.CountAsync(o => o.Phone == phone && o.Created > now.AddMinutes(-10), ct);
        if (recent >= 3) throw new InvalidOperationException("Too many requests. Try again later.");

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        context.Otps.Add(new Otp
        {
            Phone = phone,
            CodeHash = Hash(phone, code),
            ExpiresAt = now.Add(Ttl),
            Created = now
        });
        await context.SaveChangesAsync(ct);
        //var res = await sms.SendAsync(phone, $"Your verification code is {code}", ct);
        var res = new SmsApiResponse();
        res.Code = code;
        return Result.Success(res);
    }

    public async Task<bool> VerifyAsync(string phone, string code, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;

        var otp = await context.Otps
            .Where(o => o.Phone == phone && o.ConsumedAt == null && o.ExpiresAt > now)
            .OrderByDescending(o => o.Id)
            .FirstOrDefaultAsync(ct);

        if (otp is null || otp.Attempts >= MaxAttempts) return false;

        otp.Attempts++;
        var ok = CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(otp.CodeHash),
            Encoding.ASCII.GetBytes(Hash(phone, code ?? "")));
        if (ok) otp.ConsumedAt = now;

        await context.SaveChangesAsync(ct);
        return ok;
    }


    // Validates the code but leaves it usable (still counts the attempt). Used by the sign-in-or-sign-up
    // check, so the later sign-up call can verify and spend the same code.
    public Task<bool> CheckAsync(string phone, string code, CancellationToken ct = default)
    {
        return VerifyCoreAsync(phone, code, false, ct);
    }

    private async Task<bool> VerifyCoreAsync(string phone, string code, bool consume, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;

        var otp = await context.Otps
            .AsNoTracking()
            .Where(o => o.Phone == phone && o.ConsumedAt == null && o.ExpiresAt > now)
            .OrderByDescending(o => o.Id)
            .FirstOrDefaultAsync(ct);

        if (otp is null) return false;

        // Count the attempt BEFORE comparing, atomically in SQL. With the old read-modify-write, parallel
        // requests all saw Attempts = 0 and could try many codes at once. Now only requests that win
        // the increment (while Attempts < MaxAttempts) get to compare.
        var counted = await context.Otps
            .Where(o => o.Id == otp.Id && o.ConsumedAt == null && o.Attempts < MaxAttempts)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Attempts, o => o.Attempts + 1), ct);

        if (counted == 0) return false;

        var ok = CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(otp.CodeHash),
            Encoding.ASCII.GetBytes(Hash(phone, code ?? "")));

        if (!ok) return false;
        if (!consume) return true;

        // Single use: only one concurrent request can flip ConsumedAt from null.
        var consumed = await context.Otps
            .Where(o => o.Id == otp.Id && o.ConsumedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.ConsumedAt, now), ct);

        return consumed == 1;
    }

    private string Hash(string phone, string code)
    {
        var key = Encoding.UTF8.GetBytes(
            cfg["Otp:Secret"] ?? throw new InvalidOperationException("Otp:Secret missing."));
        return Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"{phone}:{code}")));
    }
}