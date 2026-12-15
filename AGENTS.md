# AGENTS.md: LeakeyBid backend (.NET)

## Mission
Build the LeakeyBid backend in C# / .NET 10 on top of the existing
PostgreSQL schema. The database already enforces money, bidding and audit
rules. Your job is a thin, safe API and worker layer over it.

## Read first, every session
1. docs/blueprint.md (sections 1, 4, 5, 6 are mandatory)
2. docs/build.md (find the current phase)
3. The SQL objects named under that phase's 'Read first' in
   db/baseline/0001_schema.sql
Precedence: SQL > mockup > blueprint > anything else. If they conflict, stop
and report; do not guess.

## Hard rules (never break)
- Never edit db/baseline. Additive SQL only in db/migrations, first line:
  -- NEEDS SENIOR APPROVAL
- Money tables are written only through the DB functions listed in
  blueprint section 6. Never INSERT/UPDATE ledger, payments, allocations.
- Never DELETE rows (tables have no_delete triggers).
- Every transaction starts with:
  select set_config('app.actor_id', @actor, true)
- Each host uses only its own DB login (app / backoffice / worker).
- Public API must never return reserve, valuation or review notes.
- Money = decimal, time = UTC, never double or client time.
- Idempotency-Key is required on money endpoints and passed through to the
  DB functions that take p_key.
- Crypto: use AesGcm, HMAC-SHA256, Argon2id only. No custom algorithms, no
  disabled certificate checks, no secrets or personal data in logs or git.
- No SQL outside repositories. No business rules in controllers.
  Controller -> Service -> Repository -> Npgsql/Dapper.

## How to work
- One phase per branch. Do exactly the tasks in that phase, nothing from
  later phases.
- Before calling any DB function, read its body. Record its RAISE messages
  and their API error codes in docs/errors.md.
- Write the tests first for rules, then the code. Integration tests run on
  PostgreSQL 16 (Testcontainers) under the REAL DB login so missing grants
  fail.
- For an OPEN item, use the default in blueprint section 18 and log it in
  docs/decisions.md with the date. Do not block on it.
- Keep PRs under ~800 changed lines (excluding generated files).

## Stop and ask only if
- a grant needed for a required action is missing,
- the SQL contradicts the mockup,
- a default could make money handling incorrect.
Otherwise keep going.

## Definition of done (every phase)
- Builds with warnings as errors; all tests pass.
- OpenAPI regenerated into docs/openapi/<host>.json.
- docs/decisions.md and docs/errors.md updated.
- docs/demo/phase-N.http runs against a fresh database.
- No TODO without an issue reference.

## End-of-phase report (print this, keep it short)
1. What was built (3-6 bullets)
2. Tests added and result
3. OPEN items used with their defaults
4. Anything blocked or surprising, with file and line references
5. Proposed next phase