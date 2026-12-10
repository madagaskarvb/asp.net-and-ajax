using CarpoolApp.Data;
using CarpoolApp.Models.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Pages.Trips;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    // Свойство, которое будет доступно в Razor-представлении
    public IList<Trip> Trips { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // Загружаем данные из БД (с включением данных о водителе)
        if (_context.Trips != null)
        {
            Trips = await _context.Trips
                .Include(t => t.Driver)
                .Where(t => t.Status == Models.Entities.Enums.TripStatus.Active)
                .OrderBy(t => t.DepartureTime)
                .ToListAsync();
        }
    }
}