using Microsoft.AspNetCore.Identity;

namespace CarpoolApp.Models.Entities;

// Наследуемся от IdentityUser, чтобы добавить свои поля
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public decimal Rating { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}