using CarpoolApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarpoolApp.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        // Получаем контекст БД, менеджер ролей и менеджер пользователей
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

        // 1. Применяем миграции (на случай, если БД не создана)
        await context.Database.MigrateAsync();

        // 2. Создаем роли
        string[] roleNames = { "Admin", "Driver", "Passenger" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 3. Создаем пользователя-админа
        var adminEmail = "admin@carpool.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        // Проверяем, существует ли админ (чтобы не дублировать при перезапуске)
        if (adminUser == null)
        {
            var newAdmin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true
            };

            // Пароль: Admin123! (минимум 6 символов, есть цифра)
            var createAdminResult = await userManager.CreateAsync(newAdmin, "Admin123!");

            if (createAdminResult.Succeeded)
            {
                // Назначаем роль Admin
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
    }
}