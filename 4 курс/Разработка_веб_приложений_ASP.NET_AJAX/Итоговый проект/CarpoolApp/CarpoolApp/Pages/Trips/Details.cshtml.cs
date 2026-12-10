using CarpoolApp.Data;
using CarpoolApp.Models.Entities;
using CarpoolApp.Models.Entities.Enums;
using CarpoolApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Pages.Trips;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly ITripNotificationService _notificationService;

    public DetailsModel(
        AppDbContext context,
        UserManager<AppUser> userManager,
        ITripNotificationService notificationService)
    {
        _context = context;
        _userManager = userManager;
        _notificationService = notificationService;
    }

    public Trip Trip { get; set; } = default!;
    public bool IsDriver { get; set; }
    public bool HasBooked { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var trip = await _context.Trips
            .Include(t => t.Driver)
            .Include(t => t.Bookings)
                .ThenInclude(b => b.Passenger)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (trip == null) return NotFound();

        Trip = trip;
        var userId = _userManager.GetUserId(User);
        IsDriver = Trip.DriverId == userId;
        HasBooked = Trip.Bookings.Any(b => b.PassengerId == userId && b.Status == BookingStatus.Booked);

        return Page();
    }

    // --- AJAX ОБРАБОТЧИК БРОНИРОВАНИЯ ---
    public async Task<IActionResult> OnPostBookAsync(int id)
    {
        var trip = await _context.Trips.FindAsync(id);
        if (trip == null)
            return new JsonResult(new { success = false, message = "Поездка не найдена" }) { StatusCode = 404 };

        var userId = _userManager.GetUserId(User);
        var user = await _userManager.FindByIdAsync(userId!);

        // 1. Проверка: водитель не может бронировать свою поездку
        if (trip.DriverId == userId)
            return new JsonResult(new { success = false, message = "Вы водитель этой поездки" }) { StatusCode = 400 };

        // 2. Проверка: есть ли свободные места
        if (trip.SeatsAvailable < 1)
            return new JsonResult(new { success = false, message = "Свободных мест нет" }) { StatusCode = 400 };

        // 3. Проверка: не забронировал ли уже
        var existingBooking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.TripId == id && b.PassengerId == userId && b.Status == BookingStatus.Booked);

        if (existingBooking != null)
            return new JsonResult(new { success = false, message = "Вы уже забронировали место" }) { StatusCode = 400 };

        // 4. Создаем бронь (меняем данные в БД через AJAX)
        var booking = new Booking
        {
            TripId = id,
            PassengerId = userId!,
            SeatsCount = 1,
            Status = BookingStatus.Booked
        };

        trip.SeatsAvailable -= 1; // Уменьшаем количество мест
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        // 5. Отправляем уведомление через SignalR всем, кто смотрит эту страницу
        if (user != null)
        {
            await _notificationService.NotifyPassengerJoined(trip.Id, trip.SeatsAvailable, user.FullName);
        }

        // Возвращаем JSON с новыми данными
        return new JsonResult(new
        {
            success = true,
            message = "Вы успешно забронировали место!",
            newSeatsAvailable = trip.SeatsAvailable
        });
    }
}