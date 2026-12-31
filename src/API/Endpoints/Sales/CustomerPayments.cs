
using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.CustomerPayments.Commands;
using Application.Features.CustomerPayments.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Sales;

public sealed class CustomerPayments : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapPost("GetAll", GetAll)
            .WithName("GetCustomerPayments")
            .Produces<ApiResponse<PaginatedList<CustomerPaymentResponse>>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<PaginatedList<CustomerPaymentResponse>>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.View);

        group.MapGet("Get/{id:Guid}", Get)
            .WithName("GetCustomerPayment")
            .Produces<ApiResponse<CustomerPaymentResponse>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<CustomerPaymentResponse>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.View);
        
        group.MapGet("GetPaymentListByCustomer/{customerId:Guid}", GetPaymentListByCustomer)
            .WithName("GetCustomerPaymentByCustomerId")
            .Produces<ApiResponse<IEnumerable<CustomerPaymentResponse>>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<IEnumerable<CustomerPaymentResponse>>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.View);

        group.MapPost("Create", Create)
            .WithName("CreateCustomerPayment")
            .Produces<ApiResponse<Guid>>(
                StatusCodes.Status201Created)
            .WithProblemApiResponses<Guid>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.Create);

        group.MapPut("Update", Update)
            .WithName("UpdateCustomerPayment")
            .Produces<ApiResponse<object>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.Edit);

        group.MapDelete("Delete/{id:Guid}", Delete)
            .WithName("DeleteCustomerPayment")
            .Produces(StatusCodes.Status204NoContent)
            .WithProblemApiResponses<object>()
            .RequireAuthorization(
                Permissions.SalesModule.CustomerPayments.Delete);
    }

    private static async Task<IResult> GetAll(
        ISender sender,
        [FromBody] GetCustomerPaymentListQuery query)
    {
        var result = await sender.Send(query);

        return result.ToApiResult(
            "Customer payments retrieved successfully");
    }

    private static async Task<IResult> Get(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new GetCustomerPaymentByIdQuery(id));

        return result.ToApiResult(
            "Customer payment retrieved successfully");
    }
    private static async Task<IResult> GetPaymentListByCustomer(
        ISender sender,
        Guid customerId)
    {
        var result = await sender.Send(
            new GetCustomerPaymentListByCustomerIdQuery(customerId));

        return result.ToApiResult(
            "Customer payment retrieved successfully");
    }

    private static async Task<IResult> Create(
        ISender sender,
        [FromBody] CreateCustomerPaymentCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Customer payment created successfully",
            StatusCodes.Status201Created);
    }

    private static async Task<IResult> Update(
        ISender sender,
        [FromBody] UpdateCustomerPaymentCommand command)
    {
        var result = await sender.Send(command);

        return result.ToApiResult(
            "Customer payment updated successfully");
    }

    private static async Task<IResult> Delete(
        ISender sender,
        Guid id)
    {
        var result = await sender.Send(
            new DeleteCustomerPaymentCommand(id));

        return result.ToApiResult(
            "Customer payment deleted successfully",
            StatusCodes.Status204NoContent);
    }
}
