# Database error catalogue

Phase 0 does not call business functions, so no function `RAISE` messages are mapped yet. Each phase must add mappings before its first function call.

Phase 1 does not call business functions; it establishes the shared PostgreSQL error-to-problem middleware and actor-scoped session abstraction used by later repositories.

## Phase 3

- `lb.issue_otp`: no explicit `RAISE`; database constraints remain surfaced through PostgreSQL error mapping.
- `lb.verify_otp`: returns stable outcomes `unknown`, `already_used`, `expired`, `locked`, `wrong_code`, and `ok`; it does not raise exceptions.
- `lb.guard_otp`: raises SQLSTATE `P0001` with `a sign-in code cannot be changed`, `attempts only go up, one at a time`, or `code already used`; this trigger protects OTP rows and is mapped to `invalid_state` when encountered.
