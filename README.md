# Cryptid Sightings Registry

A REST API for logging and verifying sightings of cryptids like Bigfoot, Nessie,
Mothman, Chupacabra and friends. Built to demonstrate REST API design depth. Correct
HTTP semantics, a domain-driven state machine, optimistic concurrency, and a
clean layered architecture.

Built with .NET 10, Minimal APIs, EF Core, and SQLite.

## What this project demonstrates

- **Correct HTTP status code semantics**: 200, 201 with `Location`, 400,
  404, 409, 412, 428 - each returned for the right reason, not by accident.
- **A domain state machine enforced over HTTP**: sightings move through
  `Submitted → UnderReview → Verified/Debunked`. Illegal transitions return
  **409 Conflict**.
- **Optimistic concurrency**: sightings carry an `ETag`; updates require an
  `If-Match` header (**428** if absent, **412** if stale), preventing lost
  updates.
- **Layered (Clean) architecture**: Domain, Application, Infrastructure, and
  API projects with dependencies pointing inward. The database is fully
  isolated to Infrastructure.
- **RFC 9457 Problem Details** for structured error responses.
- **Offset pagination** with a bounded page size and a paged-result envelope.
- **A test suite**: domain unit tests plus integration tests (via
  `WebApplicationFactory` + in-memory SQLite) that assert the full HTTP
  contract, including the 409/412/428 behaviors.

## Getting started

**Prerequisites:** .NET 10 SDK, and the EF Core CLI tool:

```bash
dotnet tool install --global dotnet-ef
```

**Run it:**

```bash
# 1. Create the database
dotnet ef database update -p src/CryptidRegistry.Infrastructure -s src/CryptidRegistry.Api

# 2. Run the API
dotnet run --project src/CryptidRegistry.Api
```

The API serves under `/v1`. Opening the base URL redirects to the interactive
API documentation (Scalar).

**Run the tests:**

```bash
dotnet test
```

## API overview

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/v1/cryptids` | List cryptids (paginated) |
| GET | `/v1/cryptids/{id}` | Get a cryptid |
| POST | `/v1/cryptids` | Create a cryptid |
| GET | `/v1/cryptids/{cryptidId}/sightings` | List a cryptid's sightings (paginated) |
| POST | `/v1/cryptids/{cryptidId}/sightings` | Report a sighting (requires `X-Investigator-Id` header) |
| GET | `/v1/sightings/{id}` | Get a sighting (returns an `ETag`) |
| PUT | `/v1/sightings/{id}/verification` | Verify / debunk / review (requires `If-Match`) |

See [DECISIONS.md](./DECISIONS.md) for the engineering reasoning behind the design.

## Project structure

```
src/
  CryptidRegistry.Domain/          Entities, value objects, the state machine
  CryptidRegistry.Application/     Use cases, DTOs, repository interfaces
  CryptidRegistry.Infrastructure/  EF Core, repository implementations
  CryptidRegistry.Api/             Endpoints, composition root, HTTP concerns
tests/
  CryptidRegistry.Tests/           Unit + integration tests
```