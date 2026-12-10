namespace CarpoolApp.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Content Security Policy (CSP)
        // Запрещает загрузку скриптов и стилей извне (разрешает только 'self' и WebSockets для SignalR)
        context.Response.Headers.Append("Content-Security-Policy",
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self' 'unsafe-inline'; " + // 'unsafe-inline' нужен для некоторых элементов Bootstrap
            "img-src 'self' data:; " +
            "connect-src 'self' ws: wss:; " + // Важно для работы SignalR (WebSockets)
            "font-src 'self'; " +
            "object-src 'none'; " +
            "frame-ancestors 'none';");

        // 2. Запрет на MIME-sniffing (браузер не будет угадывать тип файла)
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

        // 3. Защита от кликджекинга (запрет на встраивание сайта в iframe)
        context.Response.Headers.Append("X-Frame-Options", "DENY");

        // 4. Политика передачи Referer (контроль утечки информации)
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

        // 5. HSTS (Strict-Transport-Security) - принудительный HTTPS
        // Применяется только если запрос идет по HTTPS
        if (context.Request.IsHttps)
        {
            context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
        }

        // Передаем управление следующему middleware в конвейере
        await _next(context);
    }
}