using API.Extensions;
using API.Infrastructure;
using Application.Features.Identity.Auth.Commands;
using Application.Features.Identity.Auth.Models;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Identity;

public class Otp : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapPost("/", OtpRequest)
            .WithName("OtpRequest")
            .Produces(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPost("Verify", VerifyOtp)
            .WithName("VerifyOtp")
            .Produces<AuthenticatedResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
    }

    private async Task<IResult> OtpRequest(
        ISender sender,
        OtpRequestCommand command)
    {
        var result = await sender.Send(command);
        return result.Match(
            () => TypedResults.Ok(result),
            result.ToProblemDetails);
    }

    private async Task<IResult> VerifyOtp(
        ISender sender,
        VerifyOtpCommand command)
    {
        var result = await sender.Send(command);
        return result.Match(
            () => TypedResults.Ok(result.Value),
            result.ToProblemDetails);
    }
}