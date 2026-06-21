using System.Linq.Expressions;
using FleetManagement.Api.Data;
using FleetManagement.Api.DTOs;
using FleetManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Api.Services;

public record VehicleResult(bool Success, VehicleDto? Vehicle = null, string? Error = null);

public interface IVehicleService
{
    Task<PagedResult<VehicleDto>> GetPagedAsync(VehicleQueryParams query);
    Task<VehicleDto?> GetByIdAsync(int id);
    Task<VehicleResult> CreateAsync(CreateVehicleRequest request);
    Task<VehicleResult> UpdateAsync(int id, UpdateVehicleRequest request);
    Task<bool> DeleteAsync(int id);
}

public class VehicleService(AppDbContext db) : IVehicleService
{
    private const int MaxPageSize = 100;

    // Whitelisted sortable columns — protects against arbitrary/invalid sort keys.
    private static readonly Dictionary<string, Expression<Func<Vehicle, object>>> Sorters = new(StringComparer.OrdinalIgnoreCase)
    {
        ["make"] = v => v.Make,
        ["model"] = v => v.Model,
        ["year"] = v => v.Year,
        ["vehicleType"] = v => v.VehicleType,
        ["color"] = v => v.Color,
        ["vin"] = v => v.Vin,
        ["mileage"] = v => v.Mileage,
        ["fuelType"] = v => v.FuelType,
        ["status"] = v => v.Status,
        ["price"] = v => v.Price,
        ["createdAt"] = v => v.CreatedAt
    };

    public async Task<PagedResult<VehicleDto>> GetPagedAsync(VehicleQueryParams query)
    {
        IQueryable<Vehicle> q = db.Vehicles.AsNoTracking();

        // Global keyword search across Make, Model, Color and VIN (Part 3).
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(v =>
                v.Make.Contains(term) ||
                v.Model.Contains(term) ||
                v.Color.Contains(term) ||
                v.Vin.Contains(term));
        }

        var sortKey = Sorters.TryGetValue(query.SortBy ?? "", out var selector) ? selector : Sorters["createdAt"];
        var descending = !string.Equals(query.SortDir, "asc", StringComparison.OrdinalIgnoreCase);
        q = descending ? q.OrderByDescending(sortKey) : q.OrderBy(sortKey);

        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var totalItems = await q.CountAsync();
        var rows = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<VehicleDto>
        {
            Items = rows.Select(ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        };
    }

    public async Task<VehicleDto?> GetByIdAsync(int id)
    {
        var vehicle = await db.Vehicles.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
        return vehicle is null ? null : ToDto(vehicle);
    }

    public async Task<VehicleResult> CreateAsync(CreateVehicleRequest request)
    {
        var vin = request.Vin.Trim().ToUpperInvariant();
        if (await db.Vehicles.AnyAsync(v => v.Vin == vin))
            return new VehicleResult(false, Error: $"A vehicle with VIN '{vin}' already exists.");

        var vehicle = new Vehicle();
        Apply(vehicle, request, vin);
        vehicle.CreatedAt = vehicle.UpdatedAt = DateTime.UtcNow;

        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync();

        return new VehicleResult(true, ToDto(vehicle));
    }

    public async Task<VehicleResult> UpdateAsync(int id, UpdateVehicleRequest request)
    {
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle is null)
            return new VehicleResult(false, Error: "Vehicle not found.");

        var vin = request.Vin.Trim().ToUpperInvariant();
        if (await db.Vehicles.AnyAsync(v => v.Vin == vin && v.Id != id))
            return new VehicleResult(false, Error: $"A vehicle with VIN '{vin}' already exists.");

        Apply(vehicle, request, vin);
        vehicle.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return new VehicleResult(true, ToDto(vehicle));
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle is null) return false;

        db.Vehicles.Remove(vehicle);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Apply(Vehicle vehicle, VehicleWriteRequest src, string normalizedVin)
    {
        vehicle.Make = src.Make.Trim();
        vehicle.Model = src.Model.Trim();
        vehicle.Year = src.Year;
        vehicle.VehicleType = src.VehicleType;
        vehicle.Color = src.Color.Trim();
        vehicle.Vin = normalizedVin;
        vehicle.Mileage = src.Mileage;
        vehicle.FuelType = src.FuelType;
        vehicle.Status = src.Status;
        vehicle.Price = src.Price;
    }

    private static VehicleDto ToDto(Vehicle v) => new()
    {
        Id = v.Id,
        Make = v.Make,
        Model = v.Model,
        Year = v.Year,
        VehicleType = v.VehicleType,
        Color = v.Color,
        Vin = v.Vin,
        Mileage = v.Mileage,
        FuelType = v.FuelType,
        Status = v.Status,
        Price = v.Price,
        CreatedAt = v.CreatedAt,
        UpdatedAt = v.UpdatedAt
    };
}
