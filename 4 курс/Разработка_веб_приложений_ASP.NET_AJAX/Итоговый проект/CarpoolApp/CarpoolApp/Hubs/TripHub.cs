using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CarpoolApp.Hubs;

[Authorize] // Хаб защищен: неавторизованные не смогут подключиться
public class TripHub : Hub
{
    // Метод для подключения к группе конкретной поездки
    public async Task JoinTripGroup(int tripId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"trip-{tripId}");
    }

    // Метод для отключения от группы
    public async Task LeaveTripGroup(int tripId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"trip-{tripId}");
    }

    public override async Task OnConnectedAsync()
    {
        // Здесь можно логировать подключение
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Здесь можно логировать отключение
        await base.OnDisconnectedAsync(exception);
    }
}