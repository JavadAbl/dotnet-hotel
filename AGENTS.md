# Repository Guidelines

## Project Structure & Module Organization

- `src/Server/DotnetHotel.Api` hosts REST controllers, authentication, health checks, and OpenAPI.
- `src/Server/DotnetHotel.Application` contains use cases and contracts; `Domain` contains business entities and rules; `Infrastructure` contains EF Core, PostgreSQL, Identity, and JWT implementations.
- Keep business code grouped by module under `Modules/<ModuleName>/`.
- `src/Web` is the Vite React TypeScript SPA. Backend tests live under `tests/`.

## Build, Test, and Development Commands

```bash
dotnet restore DotnetHotel.sln
dotnet build DotnetHotel.sln --configuration Release
dotnet test DotnetHotel.sln --configuration Release
cd src/Web && npm install && npm run dev
docker compose -f compose.dev.yml up -d
```

Agents should use `compose.dev.yml` for local running, manual API checks, and test or debugging sessions that need infrastructure. It starts PostgreSQL and Adminer while the API and web app run locally from the host. Start it with `docker compose -f compose.dev.yml up -d` before launching those applications or exercising the API. The full `docker-compose.yml` stack is for running the containerized application together.

For a combined local development run, use `./dev.sh` on Linux/macOS or `./dev.ps1` in Windows PowerShell. These scripts start the development infrastructure, launch the API on `localhost:3000`, and launch the frontend with its development settings.

Run `dotnet tool restore` first, then use `dotnet ef database update --project src/Server/DotnetHotel.Infrastructure --startup-project src/Server/DotnetHotel.Api` after adding or changing migrations. The development Compose file provides PostgreSQL on `localhost:5432` and uses the local development database configuration.

## Coding Style & Naming Conventions

Use four spaces in C# and two spaces in TypeScript, with file-scoped namespaces and nullable reference types enabled. Use PascalCase for C# types and public members, camelCase for locals and parameters, and PascalCase component names in React. Run `npm run lint` and keep API JSON camelCase.

## Testing Guidelines

Use xUnit for backend unit and integration tests; integration tests use a disposable PostgreSQL container. Use Vitest and React Testing Library for frontend tests. Name backend tests `Method_Condition_ExpectedResult` and run all tests from the repository root with `dotnet test` or from `src/Web` with `npm test`.

## Commit & Pull Request Guidelines

Use short, imperative commit subjects such as `Add guest profile endpoint`. Pull requests should describe the behavior change, list validation commands, link the issue when applicable, and include screenshots or API examples for user-visible changes.

## Configuration & Secrets

Copy `.env.example` for local values. Keep credentials, JWT signing keys, and local overrides in environment variables or user secrets; never commit real secrets. Production deployments should apply EF migrations explicitly.
