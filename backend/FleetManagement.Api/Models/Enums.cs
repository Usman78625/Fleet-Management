namespace FleetManagement.Api.Models;

/// <summary>Allowed body styles for a vehicle (Part 2, field 4).</summary>
public enum VehicleType
{
    Sedan,
    SUV,
    Truck,
    Coupe,
    Van
}

/// <summary>Allowed fuel types for a vehicle (Part 2, field 8).</summary>
public enum FuelType
{
    Petrol,
    Diesel,
    Electric,
    Hybrid
}

/// <summary>Lifecycle status of a vehicle in the fleet (Part 2, field 9).</summary>
public enum VehicleStatus
{
    Available,
    Sold,
    Maintenance
}
