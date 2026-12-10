using CarpoolApp.Data;
using CarpoolApp.Models.Entities;
using CarpoolApp.Models.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Pages.Bookings;

[Authorize]
public class MyModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public MyModel(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<Booking> MyBookings { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        // Загружаем брони текущего пользователя, включая данные о поездке и водителе
        MyBookings = await _context.Bookings
            .Include(b => b.Trip)
                .ThenInclude(t => t!.Driver)
            .Where(b => b.PassengerId == userId && b.Status == BookingStatus.Booked)
            .ToListAsync();
    }
}