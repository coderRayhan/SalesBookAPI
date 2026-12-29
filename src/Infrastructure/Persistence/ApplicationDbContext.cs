using Application.Common.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Domain.Entities.SuperAdmin;
using Domain.Entities.Sales;

namespace Infrastructure.Persistence;
public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        :base(options)
    {
        
    }
    public DbSet<Lookup> Lookups => Set<Lookup>();

    public DbSet<LookupDetails> LookupDetails => Set<LookupDetails>();
    public DbSet<MenuSection> MenuSections => Set<MenuSection>();
    public DbSet<MenuSectionItem> MenuSectionItems => Set<MenuSectionItem>();
    public DbSet<MenuSectionSubItem> MenuSectionSubItems => Set<MenuSectionSubItem>();
    public DbSet<IdempotencyKeyEntity> IdempotencyKeys => Set<IdempotencyKeyEntity>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Sale> Sales => Set<Sale>();

    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    public DbSet<CustomerPayment> CustomerPayments => Set<CustomerPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
