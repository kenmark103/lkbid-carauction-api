# Decisions

## 2026-12-15

- Phase 0 uses the supplied exported blueprint, build plan, and schema as the source inputs because no other repository resources were present.
- Development PostgreSQL roles receive local-only passwords from `scripts/0002-dev-logins.sql`; production secrets remain environment-managed.
- Phase 1 uses a 15-minute JWT access-token default and rotating refresh-token policy as specified by blueprint section 8; token issuance is implemented with the identity phase.
- Phase 1 uses a fixed-window 120 requests/minute baseline rate limit per remote address until endpoint-specific limits are introduced.
- Phase 2 uses the blueprint default `data/raw/jdm_supplement.csv` as the future catalogue supplement; the supplied workspace contains no raw catalogue files, so the generator remains deterministic and accepts that directory when provided.
- Damage facet remains unimplemented because the schema has no damage-level column; the public view does not invent one.
- Phase 3 generates six-digit OTPs inside PublicApi and never accepts or returns the code; delivery integration is deferred to the notification phase.
- Phase 5 uses local filesystem media storage as the first implementation, with storage keys only persisted by future listing repositories; no private files are exposed as public paths.
- Phase 6 passes booking timestamps as `DateTimeOffset`; the database remains authoritative for Nairobi opening hours, capacity, cutoffs, and booking outcomes.
- Phase 12 retains the blueprint defaults: 15-minute access tokens with rotating refresh tokens, environment-configured Daraja, CSV bank imports, local media/WORM adapters first, and a 50-VU load-test baseline until a senior-approved peak target is supplied.
