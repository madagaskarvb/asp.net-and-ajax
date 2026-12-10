using CarpoolApp.Models.Entities.Enums;

namespace CarpoolApp.Models.Entities;

public class Booking
{
    // Составной первичный ключ
    public int TripId { get; set; }
    public Trip? Trip { get; set; }

    public string PassengerId { get; set; } = string.Empty;
    public AppUser? Passenger { get; set; }

    public int SeatsCount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Booked;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}