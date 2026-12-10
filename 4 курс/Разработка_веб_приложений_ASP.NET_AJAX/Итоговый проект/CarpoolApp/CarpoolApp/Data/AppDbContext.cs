using CarpoolApp.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Trip> Trips { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // --- Настройка Trip (Fluent API) ---
        builder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)"); // Точность decimal

            // Индекс для быстрого поиска и сортировки
            entity.HasIndex(e => e.DepartureTime);
            entity.HasIndex(e => e.FromLocation);

            // Связь 1:M (Один водитель - много поездок)
            entity.HasOne(t => t.Driver)
                  .WithMany() // У AppUser нет коллекции Trips, поэтому пусто
                  .HasForeignKey(t => t.DriverId)
                  .OnDelete(DeleteBehavior.Restrict); // Запрещаем удалять юзера, если у него есть поездки
        });

        // --- Настройка Booking (Связь M:N через составной ключ) ---
        builder.Entity<Booking>(entity =>
        {
            // Составной первичный ключ (Требование Блока 5)
            entity.HasKey(b => new { b.TripId, b.PassengerId });

            entity.HasOne(b => b.Trip)
                  .WithMany(t => t.Bookings)
                  .HasForeignKey(b => b.TripId)
                  .OnDelete(DeleteBehavior.Cascade); // Если удаляют поездку, удаляются и брони

            entity.HasOne(b => b.Passenger)
                  .WithMany()
                  .HasForeignKey(b => b.PassengerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}