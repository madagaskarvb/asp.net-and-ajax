Here is a comprehensive but concise `README.md` tailored for your project. You can create this file in the root of your repository (next to `Program.cs`). 

I have structured it to explicitly map to the course requirements, which will make it very easy for your instructor to grade.

***

# CarpoolApp - Real-time Ridesharing Service

CarpoolApp is a full-stack web application built with **ASP.NET Core**. It allows drivers to offer rides and passengers to book seats in real-time. The project demonstrates a clean layered architecture integrating Razor Pages, REST API, SignalR, and robust security features.

## Tech Stack & Requirements
This project fully implements the 6 required technology blocks:
1. **Razor Pages:** Server-side rendering, Tag Helpers, and Data Annotations validation.
2. **AJAX:** Seamless seat booking without page reloads, protected by CSRF tokens.
3. **REST API:** Versioned API (V1 & V2) with DTOs, JWT Authentication, and Swagger documentation.
4. **SignalR:** Real-time updates for seat availability and passenger lists using Hub Groups.
5. **EF Core (SQLite):** 5+ tables, M:N relationship via explicit join entity (`Booking`), Fluent API configuration, and automatic seeding.
6. **Security:** ASP.NET Core Identity (Cookie auth), JWT (API auth), Role-based access, CSP, and Security Headers.

## Getting Started

### Prerequisites
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (or .NET 8.0)
* Visual Studio 2022/2026 or VS Code
* EF Core CLI tools (`dotnet tool install --global dotnet-ef`)

### Setup & Run
1. Clone the repository:
   ```bash
   git clone <your-repo-url>
   cd CarpoolApp
   ```
2. Apply database migrations (creates `carpool.db`):
   ```bash
   dotnet ef database update
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser and navigate to `https://localhost:7054` (check your specific port in the console).

## Seed Data (Default Accounts)
The database is automatically seeded on the first run via `DbInitializer`.
*   **Admin Account:**
    *   **Email:** `admin@carpool.com`
    *   **Password:** `Admin123!`
*   *Note: You can register new regular users via the `/Register` page.*

## Testing the REST API
The API is secured using JWT Bearer tokens. 
1. **Swagger UI:** Navigate to `https://localhost:7054/swagger`. Use the `POST /api/auth/login` endpoint to get a token, then click the green **Authorize** button at the top to paste it.
2. **.http File:** Open the `CarpoolApp.http` file in the root directory using Visual Studio. You can run the requests directly from the IDE. Just copy the token from the login response and paste it into the `@token` variable.

## Project Architecture
The project follows a clean, layered architecture:
*   `Pages/` - Razor Pages (UI and PageModels)
*   `Controllers/` - REST API endpoints (V1 & V2)
*   `Services/` - Business logic (Token generation, SignalR notifications)
*   `Data/` - EF Core DbContext, Migrations, and Seeding
*   `Models/Entities/` - Database entities
*   `DTOs/` - Data Transfer Objects for the API
*   `Hubs/` - SignalR Hubs for real-time communication
*   `Middleware/` - Security headers (CSP, HSTS, etc.)
*   `Authorization/` - Custom policies and requirements

## Security Features
*   **CSRF Protection:** All AJAX POST requests require the `X-CSRF-TOKEN` header, extracted from a `<meta>` tag.
*   **XSS Protection:** Strict Content Security Policy (CSP) blocks inline scripts and unauthorized external sources.
*   **JWT:** API tokens expire after 60 minutes and validate claims for role-based access.
*   **Identity:** Passwords are hashed; lockout is enabled after 5 failed attempts.