namespace CarpoolApp.Services;

public interface ITripNotificationService
{
    Task NotifyPassengerJoined(int tripId, int newSeatsAvailable, string passengerName);
    Task NotifyTripStatusChanged(int tripId, string status);
}