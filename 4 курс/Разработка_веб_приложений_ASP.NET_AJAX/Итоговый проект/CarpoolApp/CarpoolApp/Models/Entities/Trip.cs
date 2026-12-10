using System.ComponentModel.DataAnnotations;
using CarpoolApp.Models.Entities.Enums;

namespace CarpoolApp.Models.Entities;

public class Trip
{
    public int Id { get; set; }

    public string DriverId { get; set; } = string.Empty;
    public AppUser? Driver { get; set; } // Навигационное свойство

    [Required(ErrorMessage = "Укажите начальную точку")]
    [StringLength(200)]
    public string FromLocation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите конечную точку")]
    [StringLength(200)]
    public string ToLocation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите время отправления")]
    public DateTime DepartureTime { get; set; }

    [Range(1, 8, ErrorMessage = "Количество мест должно быть от 1 до 8")]
    public int SeatsTotal { get; set; }

    public int SeatsAvailable { get; set; }

    [Range(0, 10000, ErrorMessage = "Некорректная цена")]
    public decimal Price { get; set; }

    public TripStatus Status { get; set; } = TripStatus.Active;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(50)]
    [Display(Name = "Машина (модель и номер)")]
    public string? CarInfo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}