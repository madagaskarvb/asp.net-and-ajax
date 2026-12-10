namespace CarpoolApp.DTOs.V1;

public class TripDto
{
    public int Id { get; set; }
    public string FromLocation { get; set; } = string.Empty;
    public string ToLocation { get; set; } = string.Empty;
    public DateTime DepartureTime { get; set; }
    public int SeatsAvailable { get; set; }
    public decimal Price { get; set; }
    public string DriverName { get; set; } = string.Empty;

    // ДОБАВЛЕНО НАМИ:
    public string? CarInfo { get; set; }
}