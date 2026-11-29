using Domain.Shared;

namespace Application.Common.Abstractions;

public interface IOtpService
{
    Task<Result> RequestAsync(string phone, CancellationToken ct = default);
    Task<bool> CheckAsync(string phone, string code, CancellationToken ct = default);
    Task<bool> VerifyAsync(string phone, string code, CancellationToken ct = default);
}