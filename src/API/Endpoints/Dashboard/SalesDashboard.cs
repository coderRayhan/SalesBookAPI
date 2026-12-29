using API.Extensions;
using API.Infrastructure;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.Dashboard.Queries;
using MediatR;

namespace API.Endpoints.Dashboard;

public sealed class SalesDashboard : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group.MapGet("GetOverview", GetOverview)
            .WithName("GetCustomerSalesOverview")
            .Produces<ApiResponse<SalesDashboardOverviewResponse>>(
                StatusCodes.Status200OK)
            .WithProblemApiResponses<SalesDashboardOverviewResponse>()
            .RequireAuthorization(
                Permissions.SalesModule.Customers.View);
    }

    private static async Task<IResult> GetOverview(ISender sender)
    {
        var result = await sender.Send(
            new GetSalesDashboardOverviewQuery());

        return result.ToApiResult(
            "Customer sales overview retrieved successfully");
    }
}
