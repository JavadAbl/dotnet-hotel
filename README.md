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
docker compose -f compose.dev.yml up -d
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:3000 dotnet run --project src/Server/DotnetHotel.Api
```

In another terminal, start the frontend:

```bash
cd src/Web && npm install && npm run dev
```

The development Compose file starts PostgreSQL on `localhost:5432` and Adminer on
http://localhost:8081. In Adminer, use `postgres` as the server and the credentials
from `.env`.

To start both applications together in development, use the script for your operating system:

```bash
# Linux/macOS
./dev.sh
```

```powershell
# Windows PowerShell
.\dev.ps1
```

These scripts start `compose.dev.yml`, run the API with the `Development` environment on
`localhost:3000`, and run `npm run dev` for the frontend. Press `Ctrl+C` to stop both
applications. Stop the development infrastructure separately with
`docker compose -f compose.dev.yml down`.

## Structure

- `src/Server`: layered ASP.NET Core modular monolith.
- `src/Server/*/Modules/<ModuleName>`: modular business areas such as Guests, Employees, and Rooms.
- `src/Web`: Vite React SPA.
- `tests`: backend unit and integration tests.

Authentication uses short-lived JWT access tokens held in memory and rotating refresh tokens in an HttpOnly cookie. Configure secrets through environment variables or user secrets.

Public account registration is disabled. On startup, the API seeds the configured administrator account. The default local credentials are `admin@dotnethotel.local` and `Admin1234!`; override them with `AdminUser__Email` and `AdminUser__Password`. Create additional login accounts by entering a login password while adding an employee in the management app.

Housekeeping push alerts are disabled until VAPID settings are provided. Generate a VAPID key pair, then set `Push__Subject`, `Push__PublicKey`, and `Push__PrivateKey` in the local environment (keep the private key out of source control). Cleaner devices can then enable alerts from the Housekeeping page; browsers require a secure origin for push, with localhost treated as secure during development.
