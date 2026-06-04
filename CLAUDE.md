# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build

# Run API
dotnet run --project Identity

# Run all tests
dotnet test

# Run a single test
dotnet test --filter "FullyQualifiedName~RoleTests.CreateRole_ShouldReturnCreatedRole"

# Add EF migration
dotnet ef migrations add <MigrationName> --project Identity.Infrastructure --startup-project Identity

# Apply migrations manually
dotnet ef database update --project Identity.Infrastructure --startup-project Identity
```

Migrations are auto-applied at startup via `AppDbSeeder.ApplySeeds()` in `Program.cs`.

## Architecture

Clean Architecture with 4 projects:

| Project | Responsibility |
|---|---|
| `Identity` | ASP.NET Core entry point — controllers, DI wiring, `Program.cs` |
| `Identity.Application` | CQRS commands, handlers, DTOs, interfaces (repositories & services) |
| `Identity.Domain` | Entities, schemas constants — no framework dependencies |
| `Identity.Infrastructure` | EF Core, repositories, KeyCloak integration, seeds, services |
| `Identity.Tests` | xUnit + Moq — currently integration-style tests against mocked repos |

**Shared library**: `AthenaUnionLibrary` is referenced as a local `.dll` from `../../AthenaUnionLibrary/`. It provides `AthenaApiResponse<T>` (response envelope), `GlobalResponseMiddleware`, and HTTP client helpers (`PostFormUrlEncoded`, `Post`).

## CQRS Flow

Every feature follows:

```
Controller → IMediator.Send(XxxCommand) → XxxHandler → AthenaApiResponse<T>
```

- Commands live in `Identity.Application/Commands/` as `record XxxCommand(XxxDto Dto) : IRequest<AthenaApiResponse<XxxResponseDto>>`
- Handlers live in `Identity.Application/Handlers/` and implement `IRequestHandler<TCommand, TResponse>`
- Controllers call `response.AsResult()` to convert the envelope to an `IActionResult`
- All handlers are registered manually in `ServiceCollectionExtensions.AddMediatorHandlers()` and also via `AddMediatR` assembly scan

## Authentication Flow

1. User POSTs credentials to `POST /api/authentication`
2. `UserAuthenticateHandler` validates against **KeyCloak** via `IIdentityProvider.UserAuthentication()`
3. On success, the handler fetches user permissions from `IUserPermissionRepository` and generates a **custom enriched JWT** using `IdentityOptions` (issuer, key, audience, expiry)
4. The enriched JWT includes permission claims (`"permission"` claim) and is what other microservices receive

KeyCloak is used as the credential store only; the JWT returned to clients is generated locally with enriched claims, not the KeyCloak token.

## Repository / UnitOfWork Pattern

All data access goes through `IUnitOfWork`, which exposes all repositories and transaction management (`BeginTransactionAsync`, `CommitAsync`, `RollbackAsync`). Handlers inject `IUnitOfWork` rather than individual repositories.

## Database

- PostgreSQL via Npgsql EF Core
- Two schemas defined in `Schemes.cs`: `security` and `institution`
- Connection string key: `"postgresql"` in `appsettings.json`
- Seeds implement `IDbSeed` in `Identity.Infrastructure.Seeds` namespace — discovered automatically by assembly scanning at startup

## Dependency Injection

All registrations are in `Identity.Infrastructure/ServiceCollectionExtensions.cs` using the C# 14 `extension(IServiceCollection services)` syntax (not traditional static extension methods). The static `SetConfiguration()` must be called before any other `Add*` method.

## KeyCloak Integration

`KeyCloakService` implements `IIdentityProvider`. It uses two clients:
- **Public client** (`ClientIdPublic`) for user password login
- **Internal client** (`ClientId` + `ClientSecret`) for admin operations (e.g., creating users via `client_credentials` grant)

`KeyCloakDelegatingHandler` is a `DelegatingHandler` attached to the typed `HttpClient<IIdentityProvider>`.
