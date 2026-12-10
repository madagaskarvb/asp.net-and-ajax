namespace CarpoolApp.DTOs.V2;

public class TripDtoV2
{
    public int Id { get; set; }
    public string FromLocation { get; set; } = string.Empty;
    public string ToLocation { get; set; } = string.Empty;
    public DateTime DepartureTime { get; set; }
    public int SeatsAvailable { get; set; }
    public decimal Price { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public decimal DriverRating { get; set; }

    // ДОБАВЛЕНО НАМИ:
    public string? CarInfo { get; set; }
}