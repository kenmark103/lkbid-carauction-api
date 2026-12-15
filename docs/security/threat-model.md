# LeakeyBid threat model

## Assets

- Bidder identity documents, mobile numbers, OTP challenges, and staff credentials.
- Deposits, payment intents, ledger records, bids, sales, and audit hashes.
- Gate-pass tokens and consignor financial statements.

## Primary threats and controls

| Threat | Control |
| --- | --- |
| Bid tampering or replay | `lb.place_bid` is the sole writer; idempotency key is required and the database locks the lot. |
| Money duplication | Payment callbacks call database functions; provider receipt/check-out uniqueness and function idempotency prevent double credit. |
| Privilege escalation | Separate DB login per host, column grants, permission-code authorization, and second-person approvals. |
| PII disclosure | Public view excludes reserve, valuation, review notes, and commission terms; sensitive IDs use AES-GCM plus HMAC. |
| OTP brute force | Database lockout at five attempts, expiry, single-use consumption, and API rate limits. |
| Gate-pass theft | Token hashes only, collector/plate checks, yard binding, expiry, and one-time use. |
| Audit tampering | Hash-chained audit batches and scheduled `audit.verify()`. |

All production secrets are environment/secret-store values; development values are isolated to local configuration.
