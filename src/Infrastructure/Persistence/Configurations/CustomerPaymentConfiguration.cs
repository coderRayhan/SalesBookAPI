using Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class CustomerPaymentConfiguration
    : IEntityTypeConfiguration<CustomerPayment>
{
    public void Configure(EntityTypeBuilder<CustomerPayment> builder)
    {
        builder.ToTable("CustomerPayments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.ShopId, x.CustomerId });

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => new { x.ShopId, x.CustomerId })
            .HasPrincipalKey(x => new { x.ShopId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}