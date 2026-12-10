using CarpoolApp.Data;
using CarpoolApp.DTOs.V1;
using CarpoolApp.Models.Entities;
using CarpoolApp.Models.Entities.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CarpoolApp.Controllers.Api.V1;

[Route("api/v1/trips")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class TripsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public TripsController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // 1. GET: api/v1/trips
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TripDto>>> GetTrips()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("Admin");

        var query = _context.Trips.Include(t => t.Driver).AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(t => t.DriverId == userId || t.Bookings.Any(b => b.PassengerId == userId));
        }

        var trips = await query.Select(t => new TripDto
        {
            Id = t.Id,
            FromLocation = t.FromLocation,
            ToLocation = t.ToLocation,
            DepartureTime = t.DepartureTime,
            SeatsAvailable = t.SeatsAvailable,
            Price = t.Price,
            DriverName = t.Driver!.FullName,
            CarInfo = t.CarInfo // ДОБАВЛЕНО
        }).ToListAsync();

        return Ok(trips);
    }

    // 2. GET: api/v1/trips/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TripDto>> GetTrip(int id)
    {
        var trip = await _context.Trips.Include(t => t.Driver).FirstOrDefaultAsync(t => t.Id == id);
        if (trip == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (trip.DriverId != userId && !User.IsInRole("Admin"))
            return Forbid();

        return Ok(new TripDto
        {
            Id = trip.Id,
            FromLocation = trip.FromLocation,
            ToLocation = trip.ToLocation,
            DepartureTime = trip.DepartureTime,
            SeatsAvailable = trip.SeatsAvailable,
            Price = trip.Price,
            DriverName = trip.Driver!.FullName,
            CarInfo = trip.CarInfo // ДОБАВЛЕНО
        });
    }

    // 3. POST: api/v1/trips
    [HttpPost]
    public async Task<ActionResult<TripDto>> CreateTrip(TripCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var trip = new Trip
        {
            DriverId = userId!,
            FromLocation = dto.FromLocation,
            ToLocation = dto.ToLocation,
            DepartureTime = dto.DepartureTime,
            SeatsTotal = dto.SeatsTotal,
            SeatsAvailable = dto.SeatsTotal,
            Price = dto.Price,
            Description = dto.Description,
            CarInfo = dto.CarInfo, // ДОБАВЛЕНО
            Status = TripStatus.Active
        };

        _context.Trips.Add(trip);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTrip), new { id = trip.Id }, dto);
    }

    // 4. PUT: api/v1/trips/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTrip(int id, TripUpdateDto dto)
    {
        var trip = await _context.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (trip.DriverId != userId && !User.IsInRole("Admin")) return Forbid();

        trip.FromLocation = dto.FromLocation;
        trip.ToLocation = dto.ToLocation;
        trip.DepartureTime = dto.DepartureTime;
        trip.SeatsTotal = dto.SeatsTotal;
        trip.Price = dto.Price;
        trip.Status = (TripStatus)dto.Status;
        trip.CarInfo = dto.CarInfo; // ДОБАВЛЕНО

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // 5. DELETE: api/v1/trips/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrip(int id)
    {
        var trip = await _context.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (trip.DriverId != userId && !User.IsInRole("Admin")) return Forbid();

        _context.Trips.Remove(trip);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}