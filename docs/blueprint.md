# LeakeyBid Backend Blueprint (.NET)

Status: v0.1 for senior review. Built from `LeakeyBid_schema.sql` (PostgreSQL 16, v2), the LeakeyBid Phase 1 mockup (109 screens) and the vehicle spreadsheets. Anything marked **OPEN** is a question for the senior. Each OPEN item has a default so work is never blocked.

## 0. How to use this document

- Audience: the implementation agent (Codex) and Kenny. `build.md` holds the phases. This file holds the rules and the design.
- Read sections 1, 4 and 5 before writing any code.
- If this document and the SQL disagree, the SQL wins. If the SQL and the mockup disagree, do not guess: add it to section 18 and carry on with the stated default.

## 1. Precedence

1. `LeakeyBid_schema.sql`: tables, constraints, triggers, functions, grants.
2. Mockup, especially the 'Flows and data entry' screen and each screen's text.
3. This blueprint.
4. The old Car Duka FastAPI repo: reference only (idempotency header, webhook signature, error shape). Nothing is copied.

## 2. What the system does

LeakeyBid runs online vehicle auctions (repossessions, insurance write-offs, disposals) for consignors such as banks and insurers. Staff set everything up. Bidders register, pay a refundable deposit (M-Pesa or bank transfer) and bid on lots. Winners pay by instalments. A gate pass releases the vehicle once it is paid in full. Consignors receive statements and payouts.

Actors: Bidder (public site/app). Staff roles: `yard_clerk`, `auction_manager`, `finance`, `legal`, `admin`. System: the worker.

The database enforces these invariants. The C# code must never re-implement or bypass them:

- A bid exists only if `lb.place_bid` accepted it.
- Money moves only through the callable functions in section 6, and every movement is a balanced ledger entry.
- Deposits are allocated, never edited. Nothing is deleted. Every change is audited (who, when, before, after).
- Sensitive changes need a second person who is not the requester.

## 3. Architecture

One solution, three hosts, shared libraries.

```
src/
  LeakeyBid.Domain/          records, enums, result types (no dependencies)
  LeakeyBid.Application/     service + repository interfaces, service implementations, DTOs, validators
  LeakeyBid.Infrastructure/  Npgsql repositories, media storage, SMS/email, Daraja, bank import, clock
  LeakeyBid.PublicApi/       bidder API         -> DB login leakeybid_app
  LeakeyBid.AdminApi/        staff API          -> DB login leakeybid_backoffice
  LeakeyBid.Worker/          jobs + callbacks   -> DB login leakeybid_worker
tools/VehicleSeedGen/        builds the make/model seed SQL
db/baseline/0001_schema.sql  the senior's file, never edited
db/migrations/               additive changes only, numbered
db/seed/                     raw SQL reference data
tests/ Unit, Integration (Testcontainers PostgreSQL 16), Contract
```

Layering: Controller -> Service (interface + implementation) -> Repository (interface + implementation) -> Npgsql.

- Controllers hold no SQL and no business rules.
- Services orchestrate and translate DB outcomes into API results.
- Repositories hold all SQL (function calls or plain statements).
- A host only ever uses its own login's connection string. PublicApi and AdminApi never reference each other.

Technology defaults (**OPEN**, confirm): .NET 10 LTS, ASP.NET Core controllers, Npgsql with Dapper (explicit SQL suits a function-heavy, trigger-heavy database; EF Core would fight the `row_version` and audit triggers), FluentValidation, Serilog, OpenTelemetry, xUnit, Testcontainers, Polly for provider calls, SignalR for live bids.

## 4. Database contract (hard rules)

- **R1 No direct money writes.** `lb.allocate`, `reverse_allocation`, `post_journal`, `create_sale` and `consume_approval` are granted to nobody. They run inside the callable functions.
- **R2 Never DELETE.** Tables have `no_delete` triggers. Only `watchlist_items`, `staff_yards` and `auction_yards` allow it. Use status changes, withdraw, cancel or deactivate, always with a reason. Only drafts can be discarded.
- **R3 Stamp the actor.** First statement of every transaction: `select set_config('app.actor_id', @actor, true)`. `audit.actor()` reads it for `created_by`/`updated_by` and the audit log. One transaction per request; `is_local = true` so pooled connections never leak an actor. **OPEN:** default actor for bidder actions is the bidder id.
- **R4 Optimistic concurrency.** Every table has `row_version`. Edits use `WHERE id = @id AND row_version = @expected`; zero rows means HTTP 409. Expose it as ETag / If-Match on staff edits.
- **R5 Idempotency.** Functions with `p_key` get the client's `Idempotency-Key` header unchanged (`place_bid`, `create_refund`, ledger functions). Public money endpoints reject a missing header with 400. A replay returns the original result.
- **R6 Money is `decimal`** (KES, `numeric(14,2)`). Never `double` or `float`.
- **R7 Time is `timestamptz`/UTC.** Never decide anything from client time. `p_client_sent_at` is recorded only.
- **R8 Grants are column-level.** Writing outside a granted column is a permission error and a bug in our code. Such errors (SQLSTATE 42501) must page someone, not be swallowed.
- **R9 Second-person approvals** go through `approval_requests` / `approval_steps` for the 14 seeded approval types. The service layer also checks requester != approver, to give a clear error before the database does.
- **R10 Secrets stay secret.** Public endpoints never select `reserve_amount`, `valuation_amount`, `reserve_snapshot`, review notes or commission terms. Public reads go through the public view (section 10).
- **R11 The schema belongs to the senior.** No edits to the baseline. Additive migrations only, each flagged for his approval.
- **R12 Outcomes vs errors.** Functions that return `accepted`/`reason` (bids, viewings) report business outcomes. Map each reason to a stable API error code. For functions that `RAISE EXCEPTION`, grep the function body and build an error catalogue in `docs/errors.md` during the phase that first calls it.

## 5. Logins and hosts

| Host | DB login | May write | May execute |
| --- | --- | --- | --- |
| PublicApi | `leakeybid_app` | bidders (insert; update `full_name`, `email`, `last_sign_in_at`), bidder\_companies, bidder\_devices, terms\_acceptances, data\_requests, deposits, payment\_intents (insert; update `status`, `failure_reason`), bank\_transfers, watchlist\_items (insert/delete) | `place_bid`, `issue_otp`, `verify_otp`, `book_viewing` |
| AdminApi | `leakeybid_backoffice` | catalogue, auctions/lots (listed columns only), consignors and statements, settings, approvals, staff tables, notifications | `pause_auction`, `resume_auction`, `decide_reserve`, `issue_gate_pass`, `use_gate_pass`, `import_statement_line`, `match_bank_transfer`, `confirm_bank_transfer`, `book_viewing` |
| Worker | `leakeybid_worker` | notifications, mpesa\_float\_checks, payment\_intents (status), audit outbox/batches | `close_lot`, `finish_auction`, `confirm_mpesa`, `reverse_payment`, `create_refund`, `start_refund_payout`, `record_payout_result`, `import_statement_line`, `anonymise_bidder`, `audit.seal_batch` |
| Reporting | `leakeybid_reporting` | nothing | read-only helpers |
| Auditor | `leakeybid_auditor` | nothing | `audit.verify`, `audit.row_hash` |

Read helpers granted to app, backoffice and worker: `payment_available`, `deposit_funded`, `deposit_available`, `instalment_paid`, `sale_outstanding`. The `lb.deposit_balances` view is readable by app, backoffice, worker and reporting.

## 6. Function catalogue

Before implementing any call, read the function body in the baseline.

| Function | Called from | Purpose |
| --- | --- | --- |
| `place_bid(lot, bidder, amount, key, client_sent_at, ip, user_agent, device, fast)` -> `bid_id, accepted, reason, high_amount, close_at` | PublicApi | The only way to bid. Handles anti-sniping via `close_at`. Known reasons: `auction_not_live`, `lot_closed`, `below_increment`, `already_leading`, `price_changed`, `deposit_insufficient`, `deposit_full`, `not_eligible`, `phone_not_verified`, `suspended`, `terms_not_accepted`. |
| `issue_otp(mobile, purpose, bidder, code, minutes)`, `verify_otp(id, code)` | PublicApi | Bidder phone verification and sign-in. |
| `book_viewing(bidder, yard, kind, starts_at, listings[], channel)` | PublicApi, AdminApi | Viewing slots. Returns `booked, reason`. |
| `pause_auction(auction, reason)`, `resume_auction(incident, approval)` | AdminApi | Live control. Resume needs an approval. |
| `decide_reserve(lot, accept, contact, evidence)` | AdminApi | Below-reserve decision after a lot closes. |
| `close_lot(lot)`, `finish_auction(auction)` | Worker | Closes at the scheduled time. Creates sales via `create_sale`. |
| `confirm_mpesa(intent, receipt, checkout, msisdn, amount, raw)` | Worker | M-Pesa callback. Idempotent on the receipt. |
| `import_statement_line(file, account_last4, value_date, amount, reference, narrative, bank_txn_id, occurrence)`, `match_bank_transfer(transfer, line)`, `confirm_bank_transfer(transfer, approval)` | AdminApi (Worker may import) | Bank reconciliation. Confirmation needs a second person. |
| `reverse_payment(payment, reason, reference)` | Worker | Provider reversal; revokes gate passes. |
| `create_refund(deposit, key)`, `start_refund_payout(refund)`, `record_payout_result(attempt, result, code, confirmed)` | Worker | Refund pipeline. |
| `issue_gate_pass(sale, code, token_hash, collector, id_last4, id_hash, yard, days)`, `use_gate_pass(token_hash, yard, device, collector_id_hash, plate_seen)` | AdminApi | Release at the yard gate. Returns a result code such as `valid`, `already_used`, `expired`, `revoked`. |
| `anonymise_bidder(bidder)` | Worker | Data-request erasure. |
| `audit.seal_batch`, `audit.verify` | Worker, Auditor | Hash-chained audit log. |

## 7. Pattern and worked example: place a bid

The same shape applies to every feature.

```csharp
// Application/Bidding/IBidService.cs
public interface IBidService
{
    Task<BidOutcome> PlaceBidAsync(PlaceBidCommand cmd, CancellationToken ct);
}

// Application/Bidding/IBidRepository.cs
public interface IBidRepository
{
    Task<BidRow> PlaceAsync(PlaceBidArgs args, Guid actorId, CancellationToken ct);
}

// Infrastructure/Bidding/BidRepository.cs  (Dapper + Npgsql)
await using var conn = await _source.OpenConnectionAsync(ct);   // leakeybid_app only
await using var tx = await conn.BeginTransactionAsync(ct);
await conn.ExecuteAsync(
    "select set_config('app.actor_id', @actor, true)", new { actor = actorId.ToString() }, tx);
var row = await conn.QuerySingleAsync<BidRow>(
    "select * from lb.place_bid(@Lot,@Bidder,@Amount,@Key,@SentAt,@Ip,@UserAgent,@Device,@Fast)", args, tx);
await tx.CommitAsync(ct);
return row;
```

Flow: the controller validates the DTO and reads `Idempotency-Key`. The service builds the args and calls the repository. It then maps `Accepted`/`Reason` to a `BidOutcome`: accepted gives 200 with `high_amount` and `close_at`; a rejected reason gives 409 or 422 per the catalogue. After an accepted bid the service publishes a `BidPlaced` event to SignalR (section 13). `p_ip` is `inet`: pass an `IPAddress`. **OPEN:** meaning of `p_fast`.

## 8. Cross-cutting rules

- **Auth, bidders:** mobile OTP through `issue_otp` / `verify_otp`, then a short-lived JWT. Device tracking in `bidder_devices`. **OPEN:** refresh-token policy. Default: 15-minute access token plus rotating refresh token.
- **Auth, staff:** invite by email (token stored only as `invite_token_hash`, 48 h), set password, enable 2-step sign-in, sessions in `staff_sessions` (revocable, checked on each request with a 30 s cache). Authorise by **permission code** (14 seeded in `permissions`), not role name. Yard-scoped data uses `staff_yards`. Nobody can change their own role.
- **Encryption at rest:** `id_number_enc` and `mfa_secret_enc` use AES-256-GCM through `System.Security.Cryptography.AesGcm`: random 96-bit nonce per value, key-id prefix for rotation, keys from a secret store (**OPEN:** which). `*_hash` columns use HMAC-SHA256 with a server-side pepper (**OPEN:** confirm the scheme). Never write custom crypto or use ECB, MD5 or plain SHA for secrets.
- **Transport:** TLS 1.3 at the edge, HSTS, no certificate-validation bypasses anywhere, including tests and provider clients.
- **Errors:** RFC 9457 problem+json with a stable `code`, plus a `traceId`.
- **Pagination:** keyset (cursor) for lists that grow (listings, bids, audit); page numbers only for small admin tables.
- **Logging:** never log OTPs, tokens, ID numbers, MSISDNs in full, bank references in full, or request bodies on money routes.
- **Rate limits:** OTP issue and verify, sign-in, bidding per bidder, search per IP.

## 9. API surface by host (grouped, mapped to mockup screens)

**PublicApi** (`/api/v1`): auth and OTP; bidder profile, company, devices, terms acceptance; search and listing detail; auctions and lots; watchlist; viewing slots and bookings; deposits (M-Pesa and bank); bidding and lot state; my sales, instalments and pay; gate pass view; notifications; data requests.

**AdminApi** (`/api/v1/admin`): staff sign-in and MFA; users, roles, yards; consignors, commission, bank accounts; listings (create, edit, review, publish, withdraw, discard) and media; imports (map columns, check rows, import); auctions (4-step wizard, publish, reschedule, cancel) and lots; live control (pause, resume, incidents, reserve decisions); bookings; deposits, refunds, forfeitures; bank transfers and statement reconciliation; sales, payments, gate passes and gate scanning; approvals queue; settings versions (deposit tiers, fees, increments); terms and FAQs; consignor statements and payouts; reports; audit viewer.

**Worker:** auction close scheduler, M-Pesa callback endpoint, deposit and intent expiry, refund payouts, notification dispatch, audit seal and outbox publish, bidder anonymisation, M-Pesa float checks.

Each phase in `build.md` produces the OpenAPI for its own routes. Screen names in the mockup are the source of the route list.

## 10. Search service (filters that work together)

The screen shows Make, Model, Year from/to, Price guide band, Location, Does it run, Damage, Gearbox and Auction, each narrowing the others. Design:

- One endpoint, `GET /api/v1/search/listings`, returns `items`, `facets` and `total` in one response.
- Each facet's counts are computed with every other active filter applied and its own filter ignored. Choosing Toyota still shows Nissan with its count, and the Model list shrinks to Toyota's models.
- Shape validated against the schema: published listings joined to vehicles, grouped per facet, using `listings_status_yard_id_idx` and `vehicles_make_id_model_id_year_of_manufacture_idx`.
- Column mapping: make, model, year from `vehicles`; price from `listings.price_guide_min` / `price_guide_max`; run state from `listings.runs`; location from the yard; gearbox from `vehicles.transmission`; auction from lots and auctions. **Damage level has no column** (see F7).
- Sorts: closing soon, recently listed, price guide low to high and high to low.
- Never query `lb.listings` directly from PublicApi. Add `db/migrations/0002_public_search.sql` with a view `lb.public_listing_cards` exposing public columns only, plus any helper function, and grant it to `leakeybid_app`. Flag for senior approval.
- Saved search with SMS/email alerts needs a table that does not exist (F3).

## 11. Vehicle catalogue seeding

Findings from the Drive folder (per-make sheets: Toyota, audi.csv, bmw, benz; `CarParts.xlsx` is not vehicle data, ignore it; the folder has a second page of files not yet reviewed):

- Columns: `objectId, Year, Make, Model, Category, createdAt, updatedAt`. It looks like a Parse export. Toyota has 579 rows from 1992 onward.
- It is US-market data (Celica, Tacoma, Tundra, T100). In the rows reviewed (1992-2003) there is no Axio, Fielder, Premio or Probox, which the mockup filters show, along with Nissan, Mazda, Isuzu and Subaru. Kenyan imports are mostly Japanese-market models, so a supplement is needed (**OPEN**, ask senior; default file `data/raw/jdm_supplement.csv`).
- `Category` is multi-valued ('Sedan, Wagon') and shows truncated in places. `Model` contains cab and trim styles ('Regular Cab', 'Xtra Cab', 'Tacoma Xtracab').

Generator rules (`tools/VehicleSeedGen`):

1. Normalise names: trim, collapse spaces, canonical case, alias map.
2. Drop pseudo-models using an editable rule list (`data/rules/trim_patterns.txt`).
3. `models.body_type` is one value: take the most frequent first category across years, mapped to a controlled list (Sedan, Hatchback, Wagon, SUV, Pickup, Van/Minivan, Coupe, Convertible, Other). Write every multi-valued case to `data/out/category_review.csv`.
4. `makes.id` (smallint) and `models.id` (integer) have no defaults. Assign IDs once in sorted order, commit the generated SQL, never renumber. New rows later get max+1.
5. Output is idempotent: `INSERT ... ON CONFLICT DO NOTHING` on `makes(name)` and `models(make_id, name)`. Verified: inserts work with the audit triggers and no actor set.
6. The year column cannot be stored (no table). Emit `data/out/model_years.csv` for a possible future table (**OPEN**, F4).

## 12. Media and documents

- `IMediaStorage` with `SaveAsync`, `OpenReadAsync`, `GetSignedUrl`. Default implementation: local filesystem. Second implementation: the senior's image server (**OPEN**: contract). Azure Blob is not planned.
- Upload checks: size limit, content-type allowlist, magic-byte check, EXIF GPS stripped, thumbnails generated. Store only the storage key in `lb.media` / `lb.documents` (read their columns in Phase 5).
- Documents (logbooks, ID copies, evidence) are private. Serve through authorised endpoints or short-lived signed URLs, never public paths.

## 13. Live bidding (real time)

SignalR hub `/hubs/auction` in PublicApi. After an accepted bid, publish `BidPlaced { lotId, highAmount, closeAt }` to group `lot:{id}`. Clients also have `GET /lots/{id}/state` as a polling fallback. The countdown uses the server's `close_at` only. Several instances need a backplane (**OPEN**; default: Redis).

## 14. Payments

- **M-Pesa (Daraja):** PublicApi inserts a `payment_intents` row and starts the STK push. The callback lands on the **Worker** host, because only the worker login can run `confirm_mpesa`. Validate a secret path token and optionally an IP allowlist, check the amount against the intent, pass the raw payload as `p_raw`, answer 200 fast. Replays must be harmless.
- **Bank transfer:** the bidder submits `bank_transfers`. Finance imports statement lines (idempotent on `bank_txn_id` + `occurrence`), matches, then confirms with a second approver. **OPEN:** statement file format.
- **Refunds:** `create_refund` -> `start_refund_payout` -> provider -> `record_payout_result`. Initiated within 24 h of close or cancellation.
- **Reversals:** `reverse_payment` undoes allocations and revokes gate passes.
- **Deadlines:** `auctions.bank_deposit_deadline` and `mpesa_deposit_deadline` are enforced by the worker.
- Payment amounts and instalment rules come from `create_sale` and settings. The mockup says deposit then balance by deadlines. Read the function, do not hard-code 25 percent or day counts.

## 15. Security checklist

No secrets in git or logs. Argon2id for passwords. Short-lived tokens. Webhook secrets and path tokens rotated. CORS allowlist. Security headers. Input validated at the edge and by the database. Dependency and container scanning in CI. Least-privilege DB logins (already designed). Backups and restore tested. PII retention follows `data_requests` and `anonymise_bidder` (**OPEN:** retention periods under the Kenya Data Protection Act).

## 16. Testing strategy

- Integration tests load the baseline into PostgreSQL 16 (Testcontainers), create the five roles, and run each repository under its **real** login so a missing grant fails in CI.
- Concurrency: 50 parallel bids on one lot; exactly one winner per amount; replaying a key returns the same `bid_id`.
- After every money flow assert: ledger entries balance, `deposit_balances` is consistent, `audit.verify()` returns no problems.
- Negative permission tests: PublicApi cannot see reserve, cannot call `confirm_mpesa`, cannot read other bidders' rows.
- Contract tests generated from OpenAPI; API tests with Playwright or Postman collections.
- `tests/acceptance_tests.py` is referenced in the SQL header but was not provided (**OPEN**). Port it to C# when received.

## 17. Mockup scope notes

Controls marked 'to confirm' on the Flows screen, and items marked 'not in the Phase 1 price', are proposals outside the signed scope. Build them last and behind a feature flag (**OPEN**: confirm scope).

## 18. Findings and open questions for the senior

Findings from reviewing the baseline (verified against PostgreSQL 16, which loads it with zero errors):

- **F1** `leakeybid_app` has table-wide `SELECT` on `lb.listings` and no row-level security exists. It can read `reserve_amount` and `valuation_amount`. Suggest column grants or a public view.
- **F2** No password hash column exists for staff, though the flow says staff set a password. Where do passwords live (another table, an identity provider)? Bidders have no credential store either (OTP only?).
- **F3** No table for saved searches, but the search screen has 'Save this search'.
- **F4** No table of valid years per model.
- **F5** `leakeybid_app` can `SELECT` bidders, deposits, payments and sales table-wide with no row-level security. Our code must always filter by the authenticated bidder. Consider RLS.
- **F6** `tests/acceptance_tests.py` was not provided.
- **F7** 'Damage: none / repairable / heavy' has no column (only `damage_points`).
- **F8** Staff MFA: `mfa_secret_enc` suggests TOTP, but the `mobile_e164` note says 2-step codes. Which one?

Open questions (default in brackets so work continues):

1. Stack confirmed as .NET 10 with Dapper rather than EF Core? \[yes\]
2. May we add `db/migrations` (public search view, saved searches, model years)? \[yes, each flagged for his approval\]
3. Staff password storage and bidder session policy (F2). \[staff: argon2id hash in a new table; bidders: OTP plus JWT\]
4. Staff MFA method (F8). \[TOTP\]
5. Daraja details: paybill or till, callback host, allowed IPs. \[env-configured, sandbox first\]
6. Bank statement format for `import_statement_line`. \[CSV upload with a column-mapping step\]
7. SMS and email providers. \[`INotificationSender` interface with console implementation\]
8. Image server API contract and key format. \[local filesystem\]
9. Real-time transport and backplane. \[SignalR, no backplane until two instances\]
10. Key management for `*_enc` and `*_hash` columns. \[environment secret now, vault later\]
11. WORM storage target for `worm_object_key`. \[local folder implementation\]
12. Damage level storage (F7). \[filter hidden until decided\]
13. JDM make/model supplement and the category vocabulary. \[section 11 defaults\]
14. Meaning of `p_fast` in `place_bid`, and the actor id for bidder actions. \[pass false; bidder id\]
15. Retention periods for personal data. \[none enforced until confirmed\]
16. Which 'to confirm' items are in scope. \[excluded\]
