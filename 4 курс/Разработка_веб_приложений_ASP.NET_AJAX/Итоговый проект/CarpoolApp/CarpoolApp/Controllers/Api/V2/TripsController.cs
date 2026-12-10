using CarpoolApp.Data;
using CarpoolApp.DTOs.V2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CarpoolApp.Controllers.Api.V2;

[Route("api/v2/trips")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class TripsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TripsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TripDtoV2>>> GetTrips()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("Admin");

        var query = _context.Trips.Include(t => t.Driver).AsQueryable();

        if (!isAdmin)
            query = query.Where(t => t.DriverId == userId || t.Bookings.Any(b => b.PassengerId == userId));

        var trips = await query.Select(t => new TripDtoV2
        {
            Id = t.Id,
            FromLocation = t.FromLocation,
            ToLocation = t.ToLocation,
            DepartureTime = t.DepartureTime,
            SeatsAvailable = t.SeatsAvailable,
            Price = t.Price,
            DriverName = t.Driver!.FullName,
            DriverRating = t.Driver.Rating,
            CarInfo = t.CarInfo // ДОБАВЛЕНО
        }).ToListAsync();

        return Ok(trips);
    }
}