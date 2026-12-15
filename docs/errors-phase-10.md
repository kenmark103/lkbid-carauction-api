# Phase 10 database error catalogue

Refund creation rejects unfinished auctions, live leading holds, outstanding sales, and empty deposits with SQLSTATE `P0001`. Payout start rejects completed/active duplicate attempts and unconfirmed previous failures. Result recording accepts `success`, `failed`, or `unknown`; only confirmed success completes the refund.
