using CarpoolApp.Data;
using CarpoolApp.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Pages.Trips;

[Authorize] // Доступ только для авторизованных
public class MyModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public MyModel(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<Trip> MyTrips { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        // Загружаем только поездки текущего пользователя
        MyTrips = await _context.Trips
            .Include(t => t.Bookings)
            .Where(t => t.DriverId == userId)
            .OrderByDescending(t => t.DepartureTime)
            .ToListAsync();
    }
}