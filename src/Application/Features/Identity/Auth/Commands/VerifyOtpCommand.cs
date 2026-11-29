using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Features.Identity.Auth.Models;
using Domain.Shared;

namespace Application.Features.Identity.Auth.Commands;

public sealed record VerifyOtpCommand(string Phone, string Otp) : ICommand<AuthenticatedResponse?>;

internal sealed class VerifyOtpCommandHandler(
    IMobileAppAuthService authService
)
    : ICommandHandler<VerifyOtpCommand, AuthenticatedResponse?>
{
    public async Task<Result<AuthenticatedResponse?>> Handle(VerifyOtpCommand request,
        CancellationToken cancellationToken)
    {
        return await authService.VerifyOtpAsync(request.Phone, request.Otp, cancellationToken);
    }
}