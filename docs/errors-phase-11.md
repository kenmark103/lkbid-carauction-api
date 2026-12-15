# Phase 11 database error catalogue

- `audit.seal_batch` returns `NULL` when no settled unsealed rows exist and otherwise returns the sealed batch id.
- `audit.verify` returns rows describing changed entries, changed batch contents, or broken batch chains.
- `lb.anonymise_bidder` raises `bidder still holds money or owes money` with SQLSTATE `P0001` when erasure would destroy financial accountability.
