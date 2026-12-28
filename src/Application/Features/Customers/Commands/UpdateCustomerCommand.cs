using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Shared;
using System.Text.Json.Serialization;

namespace Application.Features.Customers.Commands
{
    public sealed record UpdateCustomerCommand(
        Guid Id,
        string CustomerName,
        string PhoneNumber,
        string Address
        )
        : ITenantCacheInvalidatorCommand
    {
        [JsonIgnore]
        public string[] CacheKeys => [AppCacheKeys.Customers];
    }

    internal sealed class UpdateCustomerCommandHandler(
        IApplicationDbContext dbContext)
        : ICommandHandler<UpdateCustomerCommand>
    {
        public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Customers.FindAsync(request.Id, cancellationToken);

            if (entity is null) return Result.Failure(Error.NotFound(nameof(entity), ErrorMessages.EntityNotFound));

            entity.CustomerName = request.CustomerName;
            entity.PhoneNumber = request.PhoneNumber;
            entity.Address = request.Address;
            
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
