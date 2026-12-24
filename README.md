# Dotnet Hotel

A fullstack modular monolith starter with ASP.NET Core, PostgreSQL, ASP.NET Identity, React, and TypeScript.

## Prerequisites

- .NET SDK 10.0.x
- Node.js 24.x and npm
- Docker Desktop or Docker Engine with Compose

## Run locally

```bash
cp .env.example .env
docker compose up --build
```

The web app is available at http://localhost:5173 and the API at http://localhost:8080. Compose creates the local schema with EF Core `EnsureCreated`. Production deployments should create and apply migrations explicitly. After creating or changing EF Core migrations, restore the local EF tool and apply them with:

```bash
dotnet tool restore
```

```bash
dotnet ef database update \
  --project src/Server/DotnetHotel.Infrastructure \
  --startup-project src/Server/DotnetHotel.Api
```

For faster iteration, run PostgreSQL with Compose and start the API and frontend directly:

```bash
ASPNETCORE_URLS=http://localhost:8080 dotnet run --project src/Server/DotnetHotel.Api
cd src/Web && npm install && npm run dev
```

## Structure

- `src/Server`: layered ASP.NET Core modular monolith.
- `src/Server/*/Modules/Catalog`: the example business module.
- `src/Web`: Vite React SPA.
- `tests`: backend unit and integration tests.

Authentication uses short-lived JWT access tokens held in memory and rotating refresh tokens in an HttpOnly cookie. Configure secrets through environment variables or user secrets.
