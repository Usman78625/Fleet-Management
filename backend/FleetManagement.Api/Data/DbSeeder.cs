using FleetManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Api.Data;

/// <summary>
/// Applies pending migrations and pre-loads the mandatory sample data:
/// one functional test user and a set of sample vehicles. Idempotent —
/// safe to run on every startup.
/// </summary>
public static class DbSeeder
{
    public const string TestUserEmail = "admin@fleet.com";
    public const string TestUserPassword = "Password123!";

    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.Add(new User
            {
                Name = "Fleet Administrator",
                Email = TestUserEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(TestUserPassword),
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Vehicles.AnyAsync())
        {
            db.Vehicles.AddRange(SampleVehicles());
            await db.SaveChangesAsync();
        }
    }

    private static IEnumerable<Vehicle> SampleVehicles()
    {
        var now = DateTime.UtcNow;
        return
        [
            new Vehicle { Make = "Toyota", Model = "Camry",    Year = 2024, VehicleType = VehicleType.Sedan, Color = "Silver", Vin = "1HGCM82633A004352", Mileage = 15200,  FuelType = FuelType.Petrol,   Status = VehicleStatus.Available,   Price = 24500.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Honda",  Model = "Civic",    Year = 2022, VehicleType = VehicleType.Sedan, Color = "Black",  Vin = "2HGFC2F59KH512345", Mileage = 38400,  FuelType = FuelType.Petrol,   Status = VehicleStatus.Sold,        Price = 19800.50m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Ford",   Model = "F-150",    Year = 2023, VehicleType = VehicleType.Truck, Color = "White",  Vin = "1FTFW1E50PFA98765", Mileage = 21000,  FuelType = FuelType.Diesel,   Status = VehicleStatus.Available,   Price = 41250.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "BMW",    Model = "3 Series", Year = 2021, VehicleType = VehicleType.Sedan, Color = "Blue",   Vin = "WBA8E9G50GNT12321", Mileage = 52300,  FuelType = FuelType.Petrol,   Status = VehicleStatus.Maintenance, Price = 28900.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Tesla",  Model = "Model Y",  Year = 2025, VehicleType = VehicleType.SUV,   Color = "Red",    Vin = "5YJYGDEE1MF000111", Mileage = 8200,   FuelType = FuelType.Electric, Status = VehicleStatus.Available,   Price = 52990.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Toyota", Model = "RAV4",     Year = 2023, VehicleType = VehicleType.SUV,   Color = "Green",  Vin = "JTMRFREV7HD200222", Mileage = 30100,  FuelType = FuelType.Hybrid,   Status = VehicleStatus.Available,   Price = 33400.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Chevrolet", Model = "Camaro", Year = 2020, VehicleType = VehicleType.Coupe, Color = "Yellow", Vin = "1G1FB1RX0L0100333", Mileage = 41800, FuelType = FuelType.Petrol,   Status = VehicleStatus.Sold,        Price = 26750.00m, CreatedAt = now, UpdatedAt = now },
            new Vehicle { Make = "Mercedes-Benz", Model = "Sprinter", Year = 2022, VehicleType = VehicleType.Van, Color = "White", Vin = "WD3PE8CD5GP100444", Mileage = 64500, FuelType = FuelType.Diesel, Status = VehicleStatus.Maintenance, Price = 38200.00m, CreatedAt = now, UpdatedAt = now }
        ];
    }
}
