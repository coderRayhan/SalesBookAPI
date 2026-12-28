using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.Sales.Commands;
using Application.Features.Sales.Queries;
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
            .Produces<ApiResponse<PaginatedList<SalesListResponse>>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<PaginatedList<SalesListResponse>>()
            .RequireAuthorization(
                Permissions.SalesModule.Sales.View);

        group.MapGet("Get/{id:Guid}", Get)
            .WithName("GetSale")
            .Produces<ApiResponse<SaleResponse>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<SaleResponse>()
            .RequireAuthorization(
                Permissions.SalesModule.Sales.View);

        group.MapPost("Create", Create)
            .Produces<ApiResponse<Guid>>(
                StatusCodes.Status201Created)
            .WithProblemApiResponses<Guid>()
            .RequireAuthorization(
                Permissions.SalesModule.Sales.Create);

        group.MapPut("Update", Update)
            .Produces<ApiResponse<object>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.Sales.Edit);

        group.MapDelete("Delete", Delete)
            .Produces(StatusCodes.Status204NoContent)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.Sales.Delete);
    }

    private static async Task<IResult> GetAll(
        ISender sender,
        [FromBody] GetSaleListQuery query)
    {
        var result = await sender.Send(query);

        return result.ToApiResult(
            "Sales retrieved successfully");
    }

    private static async Task<IResult> Get(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new GetSaleByIdQuery(id));

        return result.ToApiResult(
            "Sale retrieved successfully");
    }

    private static async Task<IResult> Create(
        ISender sender,
        [FromBody] CreateSaleCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Sale created successfully",
            StatusCodes.Status201Created);
    }

    private static async Task<IResult> Update(
        ISender sender,
        [FromBody] UpdateSaleCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Sale updated successfully");
    }

    private static async Task<IResult> Delete(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new DeleteSaleCommand(id));

        return result.ToApiResult(
            "Sale deleted successfully",
            StatusCodes.Status204NoContent);
    }
}