using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Domain.Shared;

namespace Application.Features.Identity.Auth.Commands;

public sealed record OtpRequestCommand(string Phone) : ICommand;

internal sealed class OtpRequestCommandHandler(IOtpService otpService) : ICommandHandler<OtpRequestCommand>
{
    public async Task<Result> Handle(OtpRequestCommand request, CancellationToken cancellationToken)
    {
        // if (!PhoneNumbers.TryNormalizeBd(request.Phone, out var phone))
        //     return Result.Failure(Error.Failure("Otp.Phone", "Invalid mobile number."));

        // IOtpService (Infrastructure) enforces: 3 codes per phone per 10 minutes, 5 minute expiry,
        // code stored as an HMAC, never in clear text.
        var result = await otpService.RequestAsync(request.Phone, cancellationToken);
        return result;
    }
}