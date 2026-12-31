using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Florist> Florists => Set<Florist>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        modelBuilder.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
        modelBuilder.Entity<Order>().Property(o => o.Status).HasConversion<string>();

        // מונע מחיקה של לקוח, שוזרת או מכשיר שיש להם הזמנות
        foreach (var fk in modelBuilder.Entity<Order>().Metadata.GetForeignKeys())
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}