using System.ComponentModel.DataAnnotations;

namespace CarpoolApp.DTOs.V1;

public class TripUpdateDto
{
    [Required]
    [StringLength(200)]
    public string FromLocation { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string ToLocation { get; set; } = string.Empty;

    [Required]
    public DateTime DepartureTime { get; set; }

    public int SeatsTotal { get; set; }

    public decimal Price { get; set; }

    public int Status { get; set; }

    // ДОБАВЛЕНО НАМИ:
    [StringLength(50)]
    public string? CarInfo { get; set; }
}