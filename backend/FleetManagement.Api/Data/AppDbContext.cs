using FleetManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(256);
            entity.Property(u => u.Name).HasMaxLength(120);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            // VIN must be unique across the fleet (Part 2, field 6).
            entity.HasIndex(v => v.Vin).IsUnique();

            // Persist enums as readable strings so the DB viewer shows
            // "Available"/"Petrol" rather than opaque integers.
            entity.Property(v => v.VehicleType).HasConversion<string>().HasMaxLength(20);
            entity.Property(v => v.FuelType).HasConversion<string>().HasMaxLength(20);
            entity.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);

            // Exact monetary precision for USD prices.
            entity.Property(v => v.Price).HasColumnType("decimal(12,2)");
        });
    }
}
