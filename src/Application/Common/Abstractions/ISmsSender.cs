using Application.Common.Models;

namespace Application.Common.Abstractions;

public interface ISmsSender
{
    Task<SmsApiResponse> SendAsync(string phone, string message, CancellationToken ct);
}