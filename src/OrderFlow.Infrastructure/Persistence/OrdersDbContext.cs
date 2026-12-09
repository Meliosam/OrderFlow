using Microsoft.EntityFrameworkCore;
using OrderFlow.Domain;
using System.Reflection.Emit;

namespace OrderFlow.Infrastructure.Persistence;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(b =>
        {
            b.ToTable("orders");
            b.HasKey(o => o.Id);
            b.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            b.Ignore(o => o.Total);

            b.HasMany(o => o.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            b.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderItem>(b =>
        {
            b.ToTable("order_items");
            b.HasKey(i => i.Id);
            b.Property(i => i.UnitPrice).HasPrecision(18, 2);
        });
    }
}