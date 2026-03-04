using CozyComfort.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<BlanketModel> BlanketModels => Set<BlanketModel>();
    public DbSet<Distributor> Distributors => Set<Distributor>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<ManufacturerInventory> ManufacturerInventories => Set<ManufacturerInventory>();
    public DbSet<DistributorInventory> DistributorInventories => Set<DistributorInventory>();
    public DbSet<SellerInventory> SellerInventories => Set<SellerInventory>();
    public DbSet<CustomerOrder> CustomerOrders => Set<CustomerOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlanketModel>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);
    }
}
