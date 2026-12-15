# LeakeyBid Build Plan (build.md)

Companion to `blueprint.md`. Phases are ordered by dependency. **P1** is the demo slice (register, deposit, bid, close, pay). **P2** is everything else. Size is relative effort: S, M, L.

## Working rules for the agent

1. At the start of every phase read blueprint sections 1, 4, 5 and 6, then the SQL objects listed under 'Read first'.
2. One phase per branch and PR. Merge only when 'Done when' passes in CI. Keep PRs under about 800 changed lines, excluding generated files.
3. Never edit `db/baseline`. Additive SQL goes in `db/migrations`, each starting with the comment `-- NEEDS SENIOR APPROVAL`.
4. Before calling a DB function, read its body in the baseline. Record its `RAISE` messages and the API code each maps to in `docs/errors.md`.
5. No SQL outside repositories. No business rules in controllers. Never swallow a `PostgresException`.
6. Every endpoint has DTO validation, an authorisation policy by permission code, problem+json errors, OpenAPI annotations and an integration test that runs under the correct DB login.
7. Money is `decimal`. Time is UTC. IDs are `Guid`, except `makes` (smallint) and `models` (int).
8. If an OPEN item blocks you, use the default in blueprint section 18, log it in `docs/decisions.md` with the date, and continue.
9. Never log secrets or personal data (blueprint section 8).
10. Stop and ask only when: a grant needed for a required action is missing, the SQL contradicts the mockup, or a default could make money handling incorrect.

## Definition of done (every phase)

- Builds with warnings as errors. Unit and integration tests pass in CI, including real-login tests.
- OpenAPI regenerated and committed at `docs/openapi/<host>.json`.
- `docs/decisions.md` and `docs/errors.md` updated.
- A runnable demo script `docs/demo/phase-N.http` works against a fresh database.
- No TODO without an issue reference.

## Phase map

| # | Phase | Priority | Size | Depends on |
| --- | --- | --- | --- | --- |
| 0 | Foundation | P1 | S | none |
| 1 | Shared infrastructure | P1 | M | 0 |
| 2 | Catalogue seed, public search, demo data | P1 | M | 1 |
| 3 | Identity (bidders and staff) | P1 | L | 1 |
| 4 | Approvals and settings | P1 | M | 3 |
| 5 | Consignors, listings, media, imports | P2 | L | 4 |
| 6 | Auctions, lots, viewings | P1 | L | 4 |
| 7 | Deposits and payments in | P1 | L | 3, 4, 6 |
| 8 | Live bidding | P1 | M | 6, 7 |
| 9 | Closing, sales, gate pass | P1 (close and sale), P2 (gate) | L | 8 |
| 10 | Refunds, forfeitures, consignor statements and payouts | P2 | L | 9 |
| 11 | Notifications, audit, reporting | P2 | M | 1 |
| 12 | Hardening and handover | P2 | M | all |

Fastest route to a demo: 0, 1, 2, 3, 4, 6, 7, 8, 9. Phase 2's seed tool can run in parallel with Phase 1. Phase 5 can run in parallel with Phase 7. Until Phase 5 exists, the demo data seed from Phase 2 supplies consignors, listings and an auction.

---

## Phase 0: Foundation (P1, S)

**Goal:** the repo builds, the database runs locally, CI works.

**Read first:** blueprint sections 3 and 16.

**Tasks**

- Create the solution and folders exactly as in blueprint section 3. `Directory.Build.props` with nullable on and warnings as errors, `.editorconfig`, analyzers.
- `docker-compose.yml` with PostgreSQL 16 and a script that creates the five roles (`leakeybid_app`, `leakeybid_backoffice`, `leakeybid_worker`, `leakeybid_reporting`, `leakeybid_auditor`) as login roles with dev passwords, then applies `db/baseline/0001_schema.sql`.
- A small SQL migration runner (DbUp-style) that applies `baseline`, `migrations` and `seed` in order and records what ran.
- Health endpoints on all three hosts. CI pipeline file (default GitLab CI; Azure Pipelines is an alternative, see Additional open items).

**Done when:** `docker compose up` yields 83 tables, 64 functions and the five roles; `dotnet test` passes a grant-matrix test.

**Tests:** generate the grant matrix from blueprint section 5. For each login assert allowed calls succeed and forbidden ones fail with SQLSTATE 42501 (for example, the app login cannot execute `lb.confirm_mpesa`, and nobody can execute `lb.allocate`).

---

## Phase 1: Shared infrastructure (P1, M)

**Goal:** everything the features need, so features stay small.

**Read first:** blueprint sections 4, 7 and 8.

**Tasks**

- One `NpgsqlDataSource` per host. A unit-of-work abstraction (`IDbSession`) that opens a transaction and runs `set_config('app.actor_id', ..., true)` first.
- Dapper type handlers for `timestamptz`, `inet`, `jsonb`, `citext`, `uuid[]`.
- Problem+json middleware and the PostgreSQL error mapping table (blueprint R12). A `Result<T>` type for expected outcomes.
- `Idempotency-Key` binding and validation. Optimistic-concurrency helper (`row_version`, ETag / If-Match).
- JWT validation, permission-based authorisation policies, rate limiting, FluentValidation pipeline, Serilog with PII-safe filters, OpenTelemetry, OpenAPI generation, clock abstraction, cursor paging helper.

**Done when:** a sample endpoint writes a row and `created_by` plus the audit log entry show the right actor.

**Tests:** two sequential requests with different actors on a pooled connection never leak an actor. A failed transaction leaves nothing behind. Stale `row_version` returns 409.

---

## Phase 2: Catalogue seed, public search, demo data (P1, M)

**Goal:** vehicles exist and the filtered search works.

**Read first:** blueprint sections 10 and 11; tables `makes`, `models`, `vehicles`, `listings`, `yards`, `media`, `lots`, `auctions`.

**Tasks**

- `tools/VehicleSeedGen`: reads `data/raw/*.csv` (exported from the Drive sheets), applies the rules in blueprint section 11, writes `db/seed/010_makes_models.sql` and `data/out/category_review.csv`. Commit the generated SQL.
- `db/seed/900_dev_demo.sql` (dev only): 2 yards, 1 consignor, one settings version with deposit tiers and increment bands, about 12 vehicles and listings in mixed states, one auction with lots.
- `db/migrations/0002_public_search.sql`: view `lb.public_listing_cards` (public columns only) and grants to `leakeybid_app`.
- PublicApi: cascading `GET /makes`, `GET /models?makeId=`, `GET /search/listings` (items, facets, total), `GET /listings/{id}`.

**Done when:** choosing a make narrows models, years, prices and counts for all other filters, and every facet count matches the result list. No response ever contains reserve or valuation.

**Tests:** facet semantics (each facet ignores its own filter only). A test that fails if any public DTO contains a field named like `reserve` or `valuation`. A performance check on 50k synthetic listings with `EXPLAIN` reviewed.

**Stop and ask:** if more than 5 percent of models land in `category_review.csv` with no clear primary category.

---

## Phase 3: Identity (P1, L)

**Goal:** bidders can register and sign in; staff can be invited and sign in.

**Read first:** tables `bidders`, `bidder_companies`, `bidder_devices`, `otp_challenges`, `terms_acceptances`, `data_requests`, `staff_users`, `staff_sessions`, `staff_roles`, `staff_yards`, `roles`, `permissions`, `role_permissions`; functions `issue_otp`, `verify_otp`.

**Tasks**

- Bidder: register (only the granted insert columns), mobile OTP issue and verify (rate limited), JWT and refresh, terms acceptance, devices, company profile, edit name and email, create a data request. Encrypt ID numbers with AES-GCM and hash them with HMAC (blueprint section 8).
- Staff: invite by email, accept (set password, enable 2-step sign-in), sign in with MFA, list and revoke sessions, assign roles and yards, deactivate now or scheduled. Nobody can change their own role.
- Password storage per the default for OPEN question 3: a new table `lb.staff_credentials` in `db/migrations/0003_staff_credentials.sql` holding an Argon2id hash. Flag it for senior approval.
- Encryption service (`AesGcm` with key id) and HMAC hasher.

**Done when:** bidder register to OTP to token works end to end. Staff invite to active to sign-in works. A deactivated staff token is rejected within 30 seconds.

**Tests:** OTP brute-force lockout. Replay of a used OTP fails. ID number is never returned or logged. Giving the finance or admin role creates a `role_grant` approval request (completed in Phase 4).

---

## Phase 4: Approvals and settings (P1, M)

**Goal:** second-person control and versioned money rules.

**Read first:** `approval_types`, `approval_requests`, `approval_steps`, `settings_versions`, `deposit_tiers`, `increment_bands`, `terms_versions`, `faqs`; function `consume_approval` (read only, never call it).

**Tasks**

- `ApprovalService`: create request (type, subject, proposed values), decide, queue by permission code, requester can never approve their own, requests return to the team queue when an approver is deactivated.
- Settings: draft new version, approval (`settings_change`), start date, activation. Deposit tiers, fees, VAT, increments. Published auctions keep the rules they were published with.
- Terms and FAQs: draft, preview, publish; legal approves terms; unpublish FAQs; bidders must accept new terms before their next deposit or bid.
- Public read of the current settings, terms and FAQs.

**Done when:** a settings change goes draft, second approver, in force, with the old version kept.

**Tests:** self-approval blocked in the service and by the database. Missing permission returns 403. Each of the 14 approval types can be created and decided.

---

## Phase 5: Consignors, listings, media, imports (P2, L)

**Goal:** staff can take a consignor's letter all the way to a published listing.

**Read first:** `consignors`, `consignor_commission_terms`, `consignor_bank_accounts`, `vehicles`, `listings`, `listing_status_events`, `reserve_changes`, `condition_items`, `shot_types`, `damage_points`, `media`, `documents`, `import_batches`, `import_rows`.

**Tasks**

- Consignors: create, edit contacts, commission terms (finance, approval `commission_change`), bank accounts (approval `consignor_bank`), deactivate when no open lots or money owed.
- Listings: new, edit draft, edit published (price guide, condition and notes notify watchers; reserve change creates a `reserve_changes` row and an approval, and the old reserve stands until approved), send for review (checks block anything missing), approve or send back with reason, publish (missing shots need an `approve_missing_shots` approval), withdraw with reason, discard drafts only. Append `listing_status_events` for every transition.
- Media: `IMediaStorage` with the local implementation, upload checks and thumbnails. Damage points on a vehicle diagram. Documents (logbook, evidence), private.
- Imports: upload a spreadsheet, map columns, check rows (ready, error, duplicate), import as drafts. Bad rows and duplicates are never imported.

**Done when:** letter to new listing to photos to review to published works. A 200-row sample with 10 bad rows and 5 duplicates imports 185 drafts and reports the rest.

**Tests:** a listing in bidding is locked except for live control. A withdrawn listing with deposits queues notifications. Only the creator-independent reviewer can publish.

---

## Phase 6: Auctions, lots, viewings (P1, L)

**Goal:** staff can build, publish and reschedule an auction.

**Read first:** `auctions`, `auction_yards`, `auction_changes`, `lots`, `yards`, `yard_hours`, `yard_booking_rules`, `yard_closures`, `viewing_bookings`, `viewing_booking_lots`; function `book_viewing`.

**Tasks**

- The four-step wizard as API steps: details, lots (pick published listings, order, opening bid, scheduled closes, reserve snapshot), rules (pinned from the settings version in force), review and publish.
- Before publishing: edit freely or delete the draft. After publishing: add or remove lots until bidding opens. Reschedule or cancel needs an `auction_change` approval and notifies everyone holding a deposit.
- Yards, opening hours, slot length and capacity, closures (existing bookings moved with an SMS). Viewing booking by bidder or by a clerk for a caller (`book_viewing`). Yard's today view.
- Auction calendar and lot lists for the public site.

**Done when:** a published auction keeps its original rules after the settings change. Booking beyond capacity returns the function's reason.

**Tests:** only listed columns are updated after publish (grant test). Cancelling an auction puts its lots back to Published.

---

## Phase 7: Deposits and payments in (P1, L)

**Goal:** bidders can fund a deposit by M-Pesa or bank transfer and staff can reconcile.

**Read first:** `deposits`, `deposit_lot_holds`, `payment_intents`, `mpesa_transactions`, `bank_transfers`, `bank_statement_lines`, `reconciliation_matches`, `payments`, `payment_reversals`, `ledger_*`; functions `confirm_mpesa`, `import_statement_line`, `match_bank_transfer`, `confirm_bank_transfer`, `reverse_payment`, `deposit_funded`, `deposit_available`.

**Tasks**

- Bidder: deposit options from the settings tiers, create the deposit, M-Pesa STK push (`IMpesaClient` with a Daraja implementation and a fake), bank transfer submission with reference and proof.
- Worker: callback endpoint (blueprint section 14) calling `confirm_mpesa`. Intent and deadline expiry job.
- Admin: statement upload, line import, match suggestions, `match_bank_transfer`, `confirm_bank_transfer` with a second approver, query notes, provider reversal handling via `reverse_payment`.

**Done when:** in sandbox or the fake provider, an M-Pesa deposit becomes funded. Replaying the callback never credits twice. A wrong amount is rejected and logged.

**Tests:** ledger balances after every flow. Two staff cannot confirm the same transfer. Callback with a bad token is rejected without touching the database.

---

## Phase 8: Live bidding (P1, M)

**Goal:** bidders bid in real time; staff control the live auction.

**Read first:** `bids`, `lots`, `incidents`, `incident_lots`, `reserve_decisions`; functions `place_bid`, `pause_auction`, `resume_auction`, `decide_reserve`.

**Tasks**

- `POST /lots/{id}/bids` (blueprint section 7), reason-to-error mapping, `GET /lots/{id}/state`, bid history showing bidder numbers only.
- SignalR hub with group authorisation (only eligible bidders). Publish `BidPlaced` after commit.
- Admin live control: pause, resume (approval), incidents, below-reserve decision with contact and evidence.

**Done when:** concurrent bids resolve correctly, the anti-sniping extension reaches every client, replay with the same key returns the same `bid_id`.

**Tests:** 50 parallel bids on one lot; every reason code from `place_bid` is covered; no bid is accepted while paused.

---

## Phase 9: Closing, sales, gate pass (P1 for close and sale, P2 for gate pass, L)

**Goal:** winners pay and collect.

**Read first:** `sales`, `sale_instalments`, `fund_allocations`, `gate_passes`, `gate_scans`; functions `close_lot`, `finish_auction`, `create_sale`, `sale_outstanding`, `instalment_paid`, `issue_gate_pass`, `use_gate_pass`.

**Tasks**

- Worker scheduler: at each lot's scheduled close call `close_lot`; when all lots are closed call `finish_auction`. Single leader (Postgres advisory lock), safe to run twice.
- Bidder: my results, my sales, what to pay (from `sale_outstanding` and instalments), pay by M-Pesa or bank (reuse Phase 7).
- Gate pass: issue when paid in full (see Additional open items A), correct the collector, reissue with approval, revoke on reversal. Yard gate scan endpoint using `use_gate_pass` with the result codes (`valid`, `already_used`, `expired`, `revoked`, `id_mismatch`, `plate_mismatch`, `offline`, `checks_missing`).

**Done when:** the full demo works: register, deposit, bid, close, sale, pay, gate pass, gate scan.

**Tests:** a reversed payment revokes the pass and owes the amount again. The scheduler survives restart mid-auction without double closing.

---

## Phase 10: Refunds, forfeitures, consignor statements and payouts (P2, L)

**Read first:** `refunds`, `refund_attempts`, `forfeitures`, `consignor_statements`, `statement_lines`, `statement_deductions`, `consignor_payouts`; functions `create_refund`, `start_refund_payout`, `record_payout_result`.

**Tasks**

- Worker refund pipeline: refunds initiated within 24 hours of close or cancellation, payout through `IPayoutProvider` (fake plus real), results recorded, exception approvals.
- Forfeitures with approval for defaulting winners.
- Consignor statements: draft after each auction, check, send; a sent statement never changes, replacing creates a new version and keeps both. Deductions and commission from the terms. Payouts need an approval.

**Done when:** a cancelled auction refunds every deposit. A sent statement cannot be edited. A payout needs a second person.

---

## Phase 11: Notifications, audit, reporting (P2, M)

**Read first:** `notification_templates`, `notifications`, `audit.*` tables; functions `audit.seal_batch`, `audit.verify`, `anonymise_bidder`.

**Tasks**

- `INotificationSender` (SMS and email) with retries and dead-lettering. Templates with versioning.
- Outbox publisher and sealed-batch export to WORM storage (local implementation first). Scheduled `audit.verify` with an alert.
- Read-only audit viewer endpoints. Reporting endpoints under the reporting login. Data-request handling with `anonymise_bidder`. M-Pesa float checks.

**Done when:** `audit.verify()` is clean after the full demo, and a deliberate tamper in a test database is detected.

---

## Phase 12: Hardening and handover (P2, M)

**Tasks:** security review against blueprint section 15 with a short threat model; dependency and container scans; OWASP ASVS level 2 spot checks; k6 load test of `place_bid` at the agreed target; backup and restore drill; runbooks (auction day, M-Pesa outage, reversed payment); configuration reference; final OpenAPI per host and a Postman collection; deploy pipeline and images.

**Done when:** every OPEN item is resolved or consciously deferred in `docs/decisions.md`.

---

## Prompt template for Codex (paste per phase)

> Implement Phase N of build.md. First read blueprint.md sections 1, 4, 5 and 6, and the SQL objects listed under 'Read first'. Follow 'Tasks' and make 'Done when' pass. Use the defaults in blueprint section 18 for OPEN items and record them in docs/decisions.md. Do not edit db/baseline. Stop and ask only under the conditions in the working rules.

## Additional open items found while planning

- **A. Gate pass issuer.** `issue_gate_pass` is executable only by `leakeybid_backoffice`, but the mockup says passes are issued automatically when paid in full. Default: a background service inside AdminApi issues them.
- **B. OTP codes.** `issue_otp` takes the code as an argument, so the API generates it. Confirm how it is stored (hashed or plain) by reading the function.
- **C. Performance target.** Peak concurrent bidders and bids per second, for the Phase 12 load test.
- **D. CI and deployment.** GitLab CI or Azure DevOps, and the hosting target. Default: GitLab CI, Docker images.
- **E. Data licensing.** Whether the raw vehicle sheets may be committed. Default: keep them out of git and commit only the generated SQL.
