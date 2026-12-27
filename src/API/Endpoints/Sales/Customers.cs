using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.Customers.Commands;
using Application.Features.Customers.Queries;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Sales;

public sealed class Customers : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapPost("GetAll", GetAll)
            .WithName("GetCustomers")
            .Produces<PaginatedList<CustomerResponse>>(StatusCodes.Status200OK)
            .RequireAuthorization(Permissions.SalesModule.Customers.View);

        group.MapGet("Get/{id:Guid}", Get)
            .WithName("GetCustomer")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .RequireAuthorization(Permissions.SalesModule.Customers.View);

        group.MapPost("Create", Create)
            .WithName("CreateCustomer")
            .Produces<Guid>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .RequireAuthorization(Permissions.SalesModule.Customers.Create);

        group.MapPut("Update", Update)
            .WithName("UpdateCustomer")
            .Produces(StatusCodes.Status200OK)
            .WithProblemResponses()
            .RequireAuthorization(Permissions.SalesModule.Customers.Edit);

        group.MapDelete("Delete", Delete)
            .WithName("DeleteCustomer")
            .Produces(StatusCodes.Status204NoContent)
            .WithProblemResponses()
        .RequireAuthorization(Permissions.SalesModule.Customers.Delete);
    }

    private async Task<IResult> GetAll(
        ISender sender,
        [FromBody] GetCustomerListQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result.Value);
    }

    private async Task<IResult> Get(ISender sender, Guid Id)
    {
        var result = await sender.Send(new GetCustomerByIdQuery(Id));
        return TypedResults.Ok(result.Value);
    }
    private async Task<IResult> Create(ISender sender, [FromBody] CreateCustomerCommand command)
    {
        var result = await sender.Send(command);

        return result.Match(
            onSuccess: () => Results.CreatedAtRoute("GetCustomer", new { id = result.Value }),
            onFailure: result.ToProblemDetails);
    }

    private async Task<IResult> Update(ISender sender, [FromBody] UpdateCustomerCommand command)
    {
        var result = await sender.Send(command);

        return result.Match(
            onSuccess: () => Results.Ok(),
            onFailure: result.ToProblemDetails);
    }

    private static async Task<IResult> Delete(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new DeleteCustomerCommand(id));

        return result.Match(
            onSuccess: Results.NoContent,
            onFailure: result.ToProblemDetails);
    }
}
