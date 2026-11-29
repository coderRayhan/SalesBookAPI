using API.Extensions;
using API.Infrastructure;
using Application.Common.DapperQueries;
using Application.Common.Security;
using Application.Features.Identity.AppUsers.Commands;
using Application.Features.Identity.AppUsers.Models;
using Application.Features.Identity.AppUsers.Queries;
using Application.Features.Identity.Auth.Models;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Identity;

public class AppUser : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapPost("GetAll", GetAll)
            .WithName("GetAll")
            .Produces<PaginatedResponse<AppUserModel>>()
            .RequireAuthorization(Permissions.Admin.ApplicationUsers.View);

        group.MapGet("Get/{id}", Get)
            .WithName("GetUser")
            .Produces<AppUserModel>()
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPost("Create", Create)
            .WithName("CreateWebUser")
            .Produces<string>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPost("CreateMobileAppUser", CreateMobileAppUser)
            .WithName("CreateMobileUser")
            .Produces<AuthenticatedResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPut("Update", Update)
            .WithName("UpdateUser")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
    }

    private async Task<IResult> GetAll(ISender sender, [FromBody] GetAppUserListQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result.Value);
    }

    private async Task<IResult> Get(ISender sender, [FromRoute] string id)
    {
        var result = await sender.Send(new GetAppUserByIdQuery(id));

        return result.Match(
            () => Results.Ok(result.Value),
            result.ToProblemDetails);
    }

    private async Task<IResult> Create(ISender sender, [FromBody] CreateUserCommand command)
    {
        var result = await sender.Send(command);

        return result.Match(
            () => Results.Ok(result.Value),
            result.ToProblemDetails);
    }

    private async Task<IResult> Update(
        ISender sender,
        [FromBody] UpdateUserCommand command)
    {
        var result = await sender.Send(command);

        // if (result.IsSuccess)
        // {
        //     await signalrContext.Clients.All.ReceiveRolePermissionNotify();
        // }

        return result.Match(
            () => Results.NoContent(),
            result.ToProblemDetails);
    }

    private async Task<IResult> CreateMobileAppUser(ISender sender, [FromBody] CreateMobileAppUserCommand command)
    {
        var result = await sender.Send(command);

        return result.Match(
            () => Results.Ok(result.Value),
            result.ToProblemDetails);
    }
}