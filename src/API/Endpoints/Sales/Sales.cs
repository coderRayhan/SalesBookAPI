using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.Customers.Commands;
using Application.Features.Customers.Queries;
using Application.Features.Sales.Commands;
using Application.Features.Sales.Queries;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Sales;

public sealed class Sales : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapPost("GetAll", GetAll)
            .WithName("GetSales")
            .Produces<PaginatedList<SalesListResponse>>(StatusCodes.Status200OK)
            .RequireAuthorization(Permissions.SalesModule.Customers.View);

        group.MapGet("Get/{id:Guid}", Get)
            .WithName("GetSale")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .RequireAuthorization(Permissions.SalesModule.Customers.View);

        group.MapPost("Create", Create)
            .WithName("CreateSale")
            .Produces<Guid>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .RequireAuthorization(Permissions.SalesModule.Customers.Create);

        group.MapPut("Update", Update)
            .WithName("UpdateSale")
            .Produces(StatusCodes.Status200OK)
            .WithProblemResponses()
            .RequireAuthorization(Permissions.SalesModule.Sales.Edit);

        group.MapDelete("Delete", Delete)
            .WithName("DeleteSale")
            .Produces(StatusCodes.Status204NoContent)
            .WithProblemResponses()
        .RequireAuthorization(Permissions.SalesModule.Sales.Delete);
    }

    private async Task<IResult> GetAll(
        ISender sender,
        [FromBody] GetSaleListQuery query)
    {
        var result = await sender.Send(query);
        return TypedResults.Ok(result.Value);
    }

    private async Task<IResult> Get(ISender sender, Guid Id)
    {
        var result = await sender.Send(new GetSaleByIdQuery(Id));
        return TypedResults.Ok(result.Value);
    }
    private async Task<IResult> Create(ISender sender, [FromBody] CreateSaleCommand command)
    {
        var result = await sender.Send(command);

        return result.Match(
            onSuccess: () => Results.CreatedAtRoute("GetCustomer", new { id = result.Value }),
            onFailure: result.ToProblemDetails);
    }

    private async Task<IResult> Update(ISender sender, [FromBody] UpdateSaleCommand command)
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
            new DeleteSaleCommand(id));

        return result.Match(
            onSuccess: Results.NoContent,
            onFailure: result.ToProblemDetails);
    }
}
