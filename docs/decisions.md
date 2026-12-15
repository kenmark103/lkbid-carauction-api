# Decisions

## 2026-12-15

- Phase 0 uses the supplied exported blueprint, build plan, and schema as the source inputs because no other repository resources were present.
- Development PostgreSQL roles receive local-only passwords from `scripts/0002-dev-logins.sql`; production secrets remain environment-managed.
- Phase 1 uses a 15-minute JWT access-token default and rotating refresh-token policy as specified by blueprint section 8; token issuance is implemented with the identity phase.
- Phase 1 uses a fixed-window 120 requests/minute baseline rate limit per remote address until endpoint-specific limits are introduced.
