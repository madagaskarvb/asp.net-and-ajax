using CarpoolApp.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace CarpoolApp.Services;

public class TripNotificationService : ITripNotificationService
{
    private readonly IHubContext<TripHub> _hubContext;

    public TripNotificationService(IHubContext<TripHub> hubContext)
    {
        _hubContext = hubContext;
    }

    // Отправляем событие "PassengerJoined" только в конкретную группу поездки
    public async Task NotifyPassengerJoined(int tripId, int newSeatsAvailable, string passengerName)
    {
        await _hubContext.Clients.Group($"trip-{tripId}")
            .SendAsync("PassengerJoined", new { newSeatsAvailable, passengerName });
    }

    // Отправляем событие "TripStatusChanged"
    public async Task NotifyTripStatusChanged(int tripId, string status)
    {
        await _hubContext.Clients.Group($"trip-{tripId}")
            .SendAsync("TripStatusChanged", new { status });
    }
}