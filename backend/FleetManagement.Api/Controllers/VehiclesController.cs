using FleetManagement.Api.DTOs;
using FleetManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Api.Controllers;

[ApiController]
[Authorize] // Every vehicle endpoint requires a valid JWT (Route Guarding).
[Route("api/[controller]")]
public class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<VehicleDto>>> GetAll([FromQuery] VehicleQueryParams query)
        => Ok(await vehicleService.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VehicleDto>> GetById(int id)
    {
        var vehicle = await vehicleService.GetByIdAsync(id);
        return vehicle is null ? NotFound(new { message = "Vehicle not found." }) : Ok(vehicle);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateVehicleRequest request)
    {
        var result = await vehicleService.CreateAsync(request);
        if (!result.Success)
            return Conflict(new { message = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Vehicle!.Id }, result.Vehicle);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateVehicleRequest request)
    {
        var result = await vehicleService.UpdateAsync(id, request);
        if (!result.Success)
            return result.Error == "Vehicle not found."
                ? NotFound(new { message = result.Error })
                : Conflict(new { message = result.Error });

        return Ok(result.Vehicle);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await vehicleService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "Vehicle not found." });
    }
}
