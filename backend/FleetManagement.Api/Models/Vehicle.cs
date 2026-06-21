using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Api.Models;

/// <summary>
/// A vehicle in the fleet. Carries exactly the 10 properties required by Part 2
/// of the specification plus auditing timestamps.
/// </summary>
public class Vehicle
{
    public int Id { get; set; }

    // 1
    [Required, MaxLength(60)]
    public string Make { get; set; } = string.Empty;

    // 2
    [Required, MaxLength(60)]
    public string Model { get; set; } = string.Empty;

    // 3
    public int Year { get; set; }

    // 4
    public VehicleType VehicleType { get; set; }

    // 5
    [Required, MaxLength(40)]
    public string Color { get; set; } = string.Empty;

    // 6 — must be unique (enforced with a unique index in AppDbContext).
    [Required, MaxLength(17)]
    public string Vin { get; set; } = string.Empty;

    // 7 — odometer value in kilometres.
    public int Mileage { get; set; }

    // 8
    public FuelType FuelType { get; set; }

    // 9
    public VehicleStatus Status { get; set; }

    // 10 — monetary value in USD.
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
