using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Entities;
using VehicleService.Infrastructure.Data;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VehicleController : ControllerBase
{
    private readonly VehicleDbContext _context;

    public VehicleController(VehicleDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all vehicles with filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Vehicle>>> GetVehicles(
        [FromQuery] string? brand,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? available)
    {
        var query = _context.Vehicles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(brand))
        {
            query = query.Where(v => v.Brand == brand);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(v =>
                v.PricePerDay >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(v =>
                v.PricePerDay <= maxPrice.Value);
        }

        if (available.HasValue)
        {
            query = query.Where(v =>
                v.IsAvailable == available.Value);
        }

        var vehicles = await query.ToListAsync();

        return Ok(vehicles);
    }

    /// <summary>
    /// Get vehicle by id
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Vehicle>> GetVehicle(Guid id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound(new
            {
                message = "Vehicle not found"
            });
        }

        return Ok(vehicle);
    }

    /// <summary>
    /// Create vehicle (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Vehicle>> CreateVehicle(
        Vehicle vehicle)
    {
        vehicle.Id = Guid.NewGuid();

        _context.Vehicles.Add(vehicle);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetVehicle),
            new { id = vehicle.Id },
            vehicle);
    }

    /// <summary>
    /// Update vehicle (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateVehicle(
        Guid id,
        Vehicle updatedVehicle)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound(new
            {
                message = "Vehicle not found"
            });
        }

        vehicle.Brand = updatedVehicle.Brand;
        vehicle.Model = updatedVehicle.Model;
        vehicle.Year = updatedVehicle.Year;
        vehicle.PricePerDay =
            updatedVehicle.PricePerDay;
        vehicle.IsAvailable =
            updatedVehicle.IsAvailable;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Delete vehicle (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteVehicle(Guid id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound(new
            {
                message = "Vehicle not found"
            });
        }

        _context.Vehicles.Remove(vehicle);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}