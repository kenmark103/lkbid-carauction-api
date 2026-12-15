# Phase 7 database error catalogue

- `lb.confirm_mpesa`: raises `M-Pesa paid % but % was requested` when the callback amount differs; duplicate receipt/checkout callbacks return the existing payment without crediting twice.
- `lb.match_bank_transfer`: raises already-confirmed, non-positive statement, already-matched, or discrepancy conditions as `P0001` where applicable.
- `lb.confirm_bank_transfer`: raises missing transfer or unmatched/same-amount-required conditions as `P0001`.
- `lb.reverse_payment`: raises `payment % is already reversed` as `P0001`.
