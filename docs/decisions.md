# Decisions

## 2026-12-15

- Phase 0 uses the supplied exported blueprint, build plan, and schema as the source inputs because no other repository resources were present.
- Development PostgreSQL roles receive local-only passwords from `scripts/0002-dev-logins.sql`; production secrets remain environment-managed.
