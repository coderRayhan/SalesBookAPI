
using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.Customers.Commands;
using Application.Features.Customers.Queries;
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
            .Produces<ApiResponse<PaginatedList<CustomerResponse>>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<PaginatedList<CustomerResponse>>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.View);

        group.MapGet("Get/{id:Guid}", Get)
            .WithName("GetCustomer")
            .Produces<ApiResponse<CustomerResponse>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<CustomerResponse>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.View);

        group.MapPost("Create", Create)
            .WithName("CreateCustomer")
            .Produces<ApiResponse<Guid>>(
                StatusCodes.Status201Created)
            .WithProblemApiResponses<Guid>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.Create);

        group.MapPut("Update", Update)
            .WithName("UpdateCustomer")
            .Produces<ApiResponse<object>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.Edit);

        group.MapDelete("Delete", Delete)
            .WithName("DeleteCustomer")
            .Produces(StatusCodes.Status204NoContent)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.Delete);

        group.MapGet("GetCustomerSalesHistory/{customerId:Guid}", GetCustomerSalesHistory)
            .WithName("GetCustomerSalesHistory")
            .Produces<ApiResponse<CustomerSalesHistoryResponse>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<CustomerSalesHistoryResponse>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.View);

        group.MapGet("GetCustomerDropdownList", GetCustomerDropdownList)
            .WithName("GetCustomerDropdownList")
            .Produces<ApiResponse<IEnumerable<CustomerDropdownResponse>>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<IEnumerable<CustomerDropdownResponse>>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.View);
    }

    private static async Task<IResult> GetAll(
        ISender sender,
        [FromBody] GetCustomerListQuery query)
    {
        var result = await sender.Send(query);

        return result.ToApiResult(
            "Customers retrieved successfully");
    }

    private static async Task<IResult> Get(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new GetCustomerByIdQuery(id));

        return result.ToApiResult(
            "Customer retrieved successfully");
    }

    private static async Task<IResult> Create(
        ISender sender,
        [FromBody] CreateCustomerCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Customer created successfully",
            StatusCodes.Status201Created);
    }

    private static async Task<IResult> Update(
        ISender sender,
        [FromBody] UpdateCustomerCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Customer updated successfully");
    }

    private static async Task<IResult> Delete(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new DeleteCustomerCommand(id));

        return result.ToApiResult(
            "Customer deleted successfully",
            StatusCodes.Status204NoContent);
    }

    private static async Task<IResult> GetCustomerSalesHistory(
        ISender sender,
        Guid customerId)
    {
        var result = await sender.Send(
            new GetCustomerSalesHistoryQuery(customerId));

        return result.ToApiResult(
            "Customer sales history retrieved successfully");
    }
    private static async Task<IResult> GetCustomerDropdownList(
        ISender sender)
    {
        var result = await sender.Send(
            new GetCustomerDropdownQuery());

        return result.ToApiResult(
            "Customer Dropdown list retrieved successfully");
    }
}
