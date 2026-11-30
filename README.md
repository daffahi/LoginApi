# LoginApi

A learning project on authentication, built with Clean Architecture: register, login (JWT), and Blazor pages styled with Tailwind CSS.

![Login](docs/login.png)

## Features
- Register and login with JWT
- Passwords hashed with BCrypt
- Lock screen after 3 failed login attempts
- Endpoint documentation with Scalar

## Tech Stack
C# / .NET 10, ASP.NET Core Minimal API, EF Core (code-first), SQL Server, Blazor Server, Tailwind CSS

## Project Structure
- `LoginApi.Domain`: entities
- `LoginApi.Application`: interfaces, services, DTOs
- `LoginApi.Infrastructure`: DbContext, migrations, repositories, JWT, BCrypt
- `LoginApi.Api`: Minimal API endpoints
- `LoginApi.Web`: Blazor Server + Tailwind

Dependencies point inward: Domain depends on nothing, Application depends on Domain, Infrastructure depends on Application, and Api depends on Application and Infrastructure. The Web project only talks to the API over HTTP.

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server (any edition, including LocalDB)
- Visual Studio 2026 (or any IDE that supports .NET)

### Setup
1. Create `src/LoginApi.Api/appsettings.Development.json`. This file is git-ignored because it holds secrets:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=LoginApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Key": "REPLACE_WITH_A_SECRET_KEY_OF_AT_LEAST_32_CHARACTERS",
       "Issuer": "LoginApi",
       "Audience": "LoginApi.Web",
       "ExpiryMinutes": 60
     }
   }
   ```

2. Create the database from the migrations. In Package Manager Console, set the default project to `LoginApi.Infrastructure` and run:

   ```
   Update-Database
   ```

3. Set `LoginApi.Api` and `LoginApi.Web` as startup projects, then run.

4. Open the API documentation at `https://localhost:7020/scalar/v1`.

## API Endpoints

| Method | Route | Description |
|---|---|---|
| POST | `/api/auth/register` | Create a new account |
| POST | `/api/auth/login` | Log in and receive a JWT |

## Screenshots

| Login | Home | Lock Screen |
|---|---|---|
| ![Login](docs/login.png) | ![Home](docs/home.png) | ![Lock Screen](docs/lockscreen.png) |

## Acknowledgements
Project structure inspired by [How to structure your .NET / C# API's](https://youtu.be/ZA2X1gaAhJk?si=XFAKwyL2sP1T5xeL) by Jono Williams.
