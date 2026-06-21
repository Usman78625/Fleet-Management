using System.ComponentModel.DataAnnotations;
using FleetManagement.Api.Models;

namespace FleetManagement.Api.DTOs;

/// <summary>Shared validation surface for create/update vehicle payloads.</summary>
public abstract class VehicleWriteRequest
{
    [Required, MaxLength(60)]
    public string Make { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Year must be a valid four-digit year.")]
    public int Year { get; set; }

    [Required, EnumDataType(typeof(VehicleType))]
    public VehicleType VehicleType { get; set; }

    [Required, MaxLength(40)]
    public string Color { get; set; } = string.Empty;

    // A real VIN is exactly 17 alphanumeric characters, excluding I, O and Q
    // (to avoid confusion with 1 and 0). Uniqueness is enforced in the service layer.
    [Required]
    [RegularExpression("^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$",
        ErrorMessage = "VIN must be exactly 17 characters using letters and numbers (excluding I, O and Q).")]
    public string Vin { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Mileage cannot be negative.")]
    public int Mileage { get; set; }

    [Required, EnumDataType(typeof(FuelType))]
    public FuelType FuelType { get; set; }

    [Required, EnumDataType(typeof(VehicleStatus))]
    public VehicleStatus Status { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "Price must be a positive amount.")]
    public decimal Price { get; set; }
}

public class CreateVehicleRequest : VehicleWriteRequest { }

public class UpdateVehicleRequest : VehicleWriteRequest { }

/// <summary>Read model returned to clients.</summary>
public class VehicleDto
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public VehicleType VehicleType { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public FuelType FuelType { get; set; }
    public VehicleStatus Status { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
