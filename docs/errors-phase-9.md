# Phase 9 database error catalogue

- `lb.close_lot`: `lot % is not ready to close` when the lot is not open or its server-side close time has not arrived.
- `lb.finish_auction`: returns `lots_still_open`, `closed`, `cancelled`, or raises when the auction is not live.
- `lb.use_gate_pass`: returns `unknown`, `already_used`, `revoked`, `expired`, `checks_missing`, `id_mismatch`, `plate_mismatch`, or `valid`.
