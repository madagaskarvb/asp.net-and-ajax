using CarpoolApp.Data;
using CarpoolApp.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CarpoolApp.Models.Entities.Enums; // Убедитесь, что путь верный

namespace CarpoolApp.Pages.Trips;

[Authorize] // Только авторизованные могут создавать
public class CreateModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public CreateModel(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty]
    public Trip Trip { get; set; } = default!;

    public IActionResult OnGet()
    {
        // Устанавливаем время по умолчанию (завтра)
        Trip = new Trip { DepartureTime = DateTime.Now.AddDays(1) };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Серверная валидация через Data Annotations
        if (!ModelState.IsValid || Trip == null)
        {
            return Page();
        }

        // Получаем ID текущего пользователя
        var userId = _userManager.GetUserId(User);
        Trip.DriverId = userId!;
        Trip.SeatsAvailable = Trip.SeatsTotal; // Изначально все места свободны
        Trip.Status = TripStatus.Active;

        _context.Trips.Add(Trip);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}