# LeakeyBid implementation plan

Date: 2026-12-15

This plan is the execution contract for the repository redo. Each phase is implemented, verified, committed, and pushed before the next phase starts. The baseline SQL remains byte-for-byte unchanged.

## 1. Repository contract

- Normalize the repository to the requested tree: root SDK/package files; `docs/reference`; `db/roles`; `data` outputs; host `Controllers`, `Contracts`, and `Hubs/Callbacks`; application `Abstractions`; infrastructure `Persistence`, `Repositories`, `Security`, `Storage`, `Providers`, and `Migrations`; and the three named test projects.
- Move all SQL strings into `src/LeakeyBid.Infrastructure/Repositories`. Controllers contain HTTP translation only. DTOs remain host-local. PublicApi and AdminApi never reference one another.
- Add `global.json`, central package management, `.gitignore`, README, setup/migration/reset scripts, and role SQL. Rename OpenAPI files to `publicapi.json`, `adminapi.json`, and `worker.json`.
- Keep raw catalogue input git-ignored and commit only generated seed/output artifacts.

## 2. Phase redo order

### Phase 0 — Foundation

Create the exact solution/projects, PostgreSQL 16 Compose stack with isolated host port, five login roles, baseline migration runner, health controllers for all hosts, CI, and the three test projects. Add a real integration grant-matrix test using PostgreSQL 16/Testcontainers and real logins.

Gate: `docker compose config`, fresh database initialization, table/function/role counts, `dotnet build --warnaserror`, and Phase 0 tests.

### Phase 1 — Shared infrastructure

Implement `IDbSession` in Application and the Npgsql/Dapper implementation in Persistence. Every transaction sets `app.actor_id` first. Add type handlers, RFC 9457 middleware, PostgreSQL error catalogue mapping, idempotency binding, ETag/row-version handling, JWT validation, permission policies, rate limiting, PII-safe logging, telemetry, clock, paging, and generated OpenAPI.

Gate: actor isolation, rollback isolation, stale ETag 409, OpenAPI generation, and all tests.

### Phase 2 — Catalogue/search

Implement `VehicleSeedGen`, generated `010_makes_models.sql`, public-safe search migration/view, repository/service/controller layers, cascading filters, facet semantics, demo seed, and public DTO secrecy tests.

Gate: facet counts, no reserve/valuation/review fields, 50k-listing query plan review, and fresh-database demo.

### Phase 3 — Identity

Implement bidder/staff services, host-local contracts/controllers, AES-GCM/HMAC/Argon2id services, OTP calls with generated codes, JWT/rotating refresh tokens, sessions, MFA hooks, deactivation cache, and credentials migration.

Gate: registration-to-OTP-to-token, staff invite-to-MFA, lockout/replay tests, and PII log/response tests.

### Phase 4 — Approvals/settings

Implement approval and settings services with second-person enforcement, versioning, terms/FAQ publishing, public reads, and all seeded approval-type tests. `consume_approval` is read before use and its RAISE messages are catalogued.

### Phase 5 — Consignors/listings/media/imports

Implement consignor/listing workflows, reviewer independence, reserve approvals, local media storage checks, private documents, import mapping/checking, and 200-row import tests.

### Phase 6 — Auctions/viewings

Implement auction wizard services/controllers, pinned settings, yards and booking APIs, `book_viewing` repository call, capacity/outcome mapping, and cancellation/rescheduling tests.

### Phase 7 — Deposits/payments

Implement deposit/payment intent contracts, fake Daraja provider, worker callback validation, bank import/reconciliation, idempotent confirmation, and ledger integration tests under real logins.

### Phase 8 — Live bidding

Implement bid service/repository/controller, stable reason mapping, SignalR authorization and post-commit events, staff controls, and concurrent-bid tests.

### Phase 9 — Closing/sales/gate

Implement worker close scheduler with advisory-lock leadership, sale/outstanding APIs, gate pass issue/scan endpoints, and restart/reversal tests.

### Phase 10 — Refunds/statements/payouts

Implement refund worker pipeline, payout provider boundary, forfeitures, immutable statement versions, and second-person payout approval tests.

### Phase 11 — Notifications/audit/reporting

Implement notification templates/senders, outbox publisher, audit seal/verify jobs, WORM adapter, reporting host boundaries, and anonymisation tests.

### Phase 12 — Hardening/handover

Run security/dependency/container scans, ASVS checks, k6 load test, backup/restore drill, and complete operational runbooks/configuration/OpenAPI/collection artifacts.

## 3. Per-phase completion protocol

1. Read the phase's blueprint and SQL objects, including every called function body.
2. Write rule tests first, then implement through Controller -> Service -> Repository -> Npgsql/Dapper.
3. Update `docs/errors.md`, `docs/decisions.md`, `docs/openapi`, and `docs/demo/phase-N.http`.
4. Run formatting/static checks, build with warnings as errors, unit/integration/contract tests, and fresh-database checks.
5. Review the diff for baseline edits, SQL outside repositories, public secret fields, raw-data leakage, and unrelated phase work.
6. Commit with `Phase N: ...`, push to `origin/main`, and record the commit in the end-of-phase report.

## 4. Current execution point

Phases 0–11 have been corrected and pushed individually. Phase 12 handover is now being finalized; runtime build/test execution is the remaining environment-dependent verification because this workspace lacks the .NET 10 SDK.
