using CarMarketplace.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars { get; set; }
    public DbSet<CarImage> CarImages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);

        // Car - Seller Relationship
        builder.Entity<Car>()
            .HasOne(c => c.Seller)
            .WithMany(u => u.CarsForSale)
            .HasForeignKey(c => c.SellerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Car - Buyer Relationship
        builder.Entity<Car>()
            .HasOne(c => c.Buyer)
            .WithMany(u => u.CarsPurchased)
            .HasForeignKey(c => c.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Car - Images Relationship
        builder.Entity<Car>()
            .HasMany(c => c.Images)
            .WithOne(i => i.Car)
            .HasForeignKey(i => i.CarId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.Entity<Car>()
            .Property(c => c.Price)
            .HasColumnType("decimal(18,2)");
    }
}
