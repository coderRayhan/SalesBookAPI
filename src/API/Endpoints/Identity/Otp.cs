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
    private static readonly string RefreshTokenKey = "X-Refresh-Token";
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
        IHttpContextAccessor httpContext,
        VerifyOtpCommand command)
    {
        var result = await sender.Send(command);
        if (result.IsSuccess)
            SetRefreshTokenInCookie(httpContext, result.Value.RefreshToken, result.Value.RefreshTokenExpiresOn);
        return result.Match(
            () => TypedResults.Ok(result.Value),
            result.ToProblemDetails);
    }

    private static void SetRefreshTokenInCookie(
    IHttpContextAccessor httpContextAccessor,
    string refreshToken,
    DateTime expiresOn)
    {
        var context = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext unavailable.");

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = new DateTimeOffset(
                DateTime.SpecifyKind(expiresOn, DateTimeKind.Utc))
        };

        context.Response.Cookies.Append(
            RefreshTokenKey,
            refreshToken,
            cookieOptions);
    }
}