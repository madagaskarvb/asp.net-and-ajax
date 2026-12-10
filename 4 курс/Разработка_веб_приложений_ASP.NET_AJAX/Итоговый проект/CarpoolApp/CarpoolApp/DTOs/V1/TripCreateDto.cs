using System.ComponentModel.DataAnnotations;

namespace CarpoolApp.DTOs.V1;

public class TripCreateDto
{
    [Required]
    [StringLength(200)]
    public string FromLocation { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string ToLocation { get; set; } = string.Empty;

    [Required]
    public DateTime DepartureTime { get; set; }

    [Range(1, 8)]
    public int SeatsTotal { get; set; }

    [Range(0, 10000)]
    public decimal Price { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    // ДОБАВЛЕНО НАМИ:
    [StringLength(50)]
    public string? CarInfo { get; set; }
}