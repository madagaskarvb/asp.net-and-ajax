using CarpoolApp.DTOs.Auth;
using CarpoolApp.Models.Entities;
using CarpoolApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration; // Добавили using

namespace CarpoolApp.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly TokenService _tokenService;
    private readonly IConfiguration _configuration; // 1. Добавили поле

    // 2. Добавили IConfiguration в конструктор
    public AuthController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        TokenService tokenService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _configuration = configuration; // 3. Сохранили ссылку
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        // Ищем пользователя по email
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Unauthorized(new { message = "Неверный email или пароль" }); // 401
        }

        // Проверяем пароль через CheckPasswordSignInAsync
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Неверный email или пароль" }); // 401
        }

        // Генерируем токен
        var token = await _tokenService.CreateTokenAsync(user);

        // 4. Используем внедренный _configuration вместо Configuration
        var expiryMinutes = double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!);

        return Ok(new LoginResponseDto
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        });
    }
}