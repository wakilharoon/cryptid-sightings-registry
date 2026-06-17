# Engineering Decisions

This document explains the *why* behind the design. Each entry states a
decision, the reasoning, the tradeoff accepted and what
I'd do differently at larger scale.

## Architecture

### Layered (Clean) architecture with inward-pointing dependencies

The solution is split into Domain, Application, Infrastructure and API
projects. Dependencies point inward. Domain depends on nothing. Application
depends only on Domain. Infrastructure and API sit on the outside.

**Why:** It keeps the domain pure and the database fully isolated. EF Core is
referenced *only* by Infrastructure, so a change of database or ORM touches
exactly one project. It also forces a clean separation between domain entities
and the shapes exposed over HTTP.

**Tradeoff:** More projects and indirection than a single-project app needs.
For a CRUD app of this size, that's arguably over-engineering, but the project
exists to demonstrate the separation, and the boundaries are what make the
REST design honest.

### Repository pattern over the DbContext

The Application layer defines repository interfaces (`ISightingRepository`,
`ICryptidRepository`). Infrastructure implements them with EF Core.

**Why:** It's the seam that realizes the dependency inversion. Application
states *what* it needs without referencing EF, and it makes the use cases
testable against mocks.

**Tradeoff:** EF's `DbContext` is already a repository/unit-of-work, so this is
arguably wrapping an abstraction in another abstraction. On a smaller project
I'd skip it and use `DbContext` directly. It earns its place here because the
architecture is explicitly built to demonstrate clean separation. I did not add
a separate Unit of Work type, since `SaveChangesAsync` already serves that role.

### DTOs separate from entities. Entities never leave the Application layer

Every resource has request/response DTOs. Services map entities to DTOs before
returning. Entities are never serialized directly.

**Why:** The representation is decoupled from the internal
model. The entity can change without breaking clients, and clients can't see or
set internal state. This is the "representation" in REST made concrete.

**Tradeoff:** A mapping layer to maintain. I considered double-mapping
(entity → app DTO → API DTO) for stricter isolation but judged it overkill at
this size. One DTO layer in Application is the right amount of separation here.

## Domain modelling

### Rich domain model with a state machine

`Sighting` has private setters and a validating constructor. Status changes only
through `Verify()`, `Debunk()`, `StartReview()`, which enforce a state machine
(`Submitted → UnderReview → Verified/Debunked`, with re-open transitions).
Illegal transitions throw a typed `InvalidStateTransitionException`.

**Why:** The object cannot be put into an illegal state, regardless of how
calling code behaves. This is what lets the API return an *honest* 409. The
rule is enforced in the domain, not checked in a controller.

**Tradeoff:** More code than public setters. The payoff is integrity and a
single, readable place where the rules live.

### Coordinates as an immutable value object

Latitude/longitude is a `record` that validates its own bounds and has value
equality.

**Why:** A coordinate is defined by its values, not an identity. It should be
impossible to construct an invalid one. Modeling it as a value object also maps
cleanly to two columns on the parent table rather than a needless separate table.

### A private constructor for EF reconstruction

Entities have a private parameterless constructor used only by EF.

**Why:** EF must rebuild a stored entity without running the public
constructor's "birth" logic. The private constructor lets EF materialize via 
reflection while keeping the public constructor the only door for application code. 
Invariants stay intact for real callers.

**Tradeoff:** This is a small, deliberate leak of a persistence concern into the
domain. A purer alternative (separate persistence models) avoids it at the cost
of a parallel set of classes and mapping. I judged the leak not worth that cost here.

## HTTP / REST semantics

### Verification modelled as a sub-resource, not a writable status field

Transitions happen via `PUT /v1/sightings/{id}/verification` with the intended
status, not `PATCH /sightings/{id}` setting `status` directly.

**Why:** A writable `status` field would let a client bypass the state machine
(e.g. jump straight to Verified). Modelling verification as a sub-resource means
the client *requests a transition* and the domain decides legality. An illegal
request returns 409. It also keeps the URL clean for future sub-resources.

### Status codes

- **201 + `Location`** for creation, communicates "created" and where the new
  resource lives, not just "OK".
- **404** when a path identifier doesn't exist (an addressing failure).
- **409** for illegal state transitions (conflict with current state).
- **412 / 428** for optimistic concurrency (see below).
- **400** for malformed/unparseable requests *and* for validation failures.

### Validation failures return 400, not 422

The spec distinguishes 400 (malformed) from 422 (well-formed but semantically
invalid). Validation failures arguably fit 422.

**Why I chose 400:** Simplicity and broad recognition. .NET's minimal-API
validation returns 400 by default. I use 400 for all client-input errors.

**Tradeoff:** Slightly less granular semantics. A stricter API would promote
validation failures to 422 via a ProblemDetails customization. I'm aware of the
distinction and chose the simpler, convention-aligned contract.

### Centralized exception-to-status mapping

A single `IExceptionHandler` maps domain exceptions to status codes
(`InvalidStateTransitionException → 409`, `DbUpdateConcurrencyException → 412`,
`ArgumentException → 422`, `BadHttpRequestException → 400`).

**Why:** Endpoints express only their happy path and not-found case. Cross-
cutting error translation lives in one place. Adding a new failure mode is a
one-line change. The domain throws in its own vocabulary and never references
HTTP.

**Tradeoff:** Catching `DbUpdateConcurrencyException` globally is broad. A larger
app might handle it closer to the operation to add retries.

## Concurrency

### Optimistic concurrency via ETag / If-Match, required on updates

`GET` returns a weak `ETag`. `PUT verification` requires `If-Match`: absent → 428
Precondition Required, stale → 412 Precondition Failed.

**Why:** Prevents lost updates without locking. Requiring `If-Match` 
guarantees every mutation is concurrency-checked. The weak
ETag is derived from a version token. It's marked weak (`W/`) because it tracks
entity version, not byte-identical representation.

**Tradeoff:** Stricter for clients. For a portfolio piece this is the stronger, 
more complete demonstration: a real API might make it optional depending on clients.

### SQLite-appropriate concurrency token (not IsRowVersion)

SQLite has no native rowversion type, so the token is an application-managed
`Guid`, stamped on insert/update in a `SaveChangesAsync` override, marked
`IsConcurrencyToken()`.

**Why:** `IsRowVersion()` is SQL Server-specific and doesn't auto-populate on
SQLite. The application-managed Guid achieves identical optimistic-concurrency
behavior (and the resulting 412) on SQLite.

**Tradeoff:** The token only changes for writes that go through `SaveChanges`;
a database-native rowversion would also catch out-of-band SQL writes. All writes
in this app go through EF, so this is sufficient.

## Persistence

### Timestamps stored as Unix-millisecond integers

`DateTimeOffset` values are stored via an EF value converter as Unix-ms longs.

**Why:** SQLite can't `ORDER BY` `DateTimeOffset`. Integer storage sorts
correctly and efficiently. This normalizes all times to UTC.

**Tradeoff:** Loses the original offset (everything round-trips as UTC).
Acceptable because absolute time is what the domain cares about. Storing ISO
8601 strings would preserve offset at some storage/comparison cost.

### Migrations applied as a separate step, not on startup

The app does not call `Database.Migrate()` at startup. Migrations are applied via
the EF CLI as a documented setup step.

**Why:** Auto-migrating on startup races across multiple instances and couples
schema changes to app boot. A separate, gated migration step is the production
pattern. The README documents the one command needed.

### List ordering includes a unique tiebreaker

List queries order by the primary sort key *then* by `Id`.

**Why:** Without a unique tiebreaker, rows with equal sort keys can be returned
in unstable order, causing duplicates or skips across paginated requests. The
`Id` tiebreaker makes pagination deterministic.

## Pagination

### Offset pagination with a clamped page size

`?page=&pageSize=`, with page size clamped server-side to a max of 100, returning
a paged envelope (`items`, `page`, `pageSize`, `totalCount`, `totalPages`).

**Why:** Simple, supports arbitrary page access, fine for this domain's scale.
Clamping prevents unbounded result requests. The envelope makes results
navigable rather than a bare array.

**Tradeoff:** Offset pagination is unstable under concurrent inserts and slow at
deep offsets. Cursor pagination would fix both and is the upgrade path if this
became a high-write feed. I chose offset for simplicity given the scale.

## Identity / auth (out of scope)

### Reporter identity via an `X-Investigator-Id` header

There is no authentication. The "who reported this" identity comes from an
`X-Investigator-Id` header as a stand-in.

**Why:** Keeps the focus on REST design. Modelling identity as ambient request
context (a header) rather than a body field means introducing real auth later is
a localized change that doesn't alter the API contract. A missing/empty header
returns 400 (with real auth this would be 401).

**Tradeoff:** Not secure. Any caller can claim any identity. Deliberate, since
auth is out of scope for what this project demonstrates.

## Testing

### Integration tests via WebApplicationFactory + in-memory SQLite

Integration tests run the full app in-memory against in-memory *SQLite*, 
with one connection held open for the test's lifetime. Domain logic is also 
covered by fast unit tests.

**Why:** Integration tests prove the REST contract (status codes, headers,
concurrency) through the real pipeline. In-memory SQLite is the real engine, so
value converters and the concurrency token behave as in production. Schema is 
built with `EnsureCreated()` for speed. Migrations are exercised in the dev/deploy 
flow instead.

**Tradeoff:** Tests share one database per class and rely on unique IDs for
isolation rather than a fresh database per test. This is faster but slightly less isolated.

## Future work

Deliberately scoped out, in rough priority order:

- **Authentication & authorization**: replace the `X-Investigator-Id` header
  with real auth (e.g. JWT). Reporter identity comes from the token, and missing
  identity becomes 401. The header design is intended to make this a localized
  change.
- **HATEOAS / hypermedia**: Responses could carry links to
  valid next actions (e.g. a Submitted sighting linking to its verification
  endpoint).
- **Filtering and sorting** on list endpoints (`?status=`, `?near=lat,lng,radius`,
  `?sort=`), applied consistently across resources.
- **Cursor pagination** as an alternative to offset, if write volume grew.
- **Cryptid update/delete**: Currently create/read only by design. Sightings
  carry the rich lifecycle.
- **Votes sub-resource** (`/sightings/{id}/votes`) for community credibility
  scoring, demonstrating idempotent voting.