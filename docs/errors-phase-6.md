# Phase 6 database error catalogue

`lb.book_viewing` raises SQLSTATE `P0001` with `this yard takes no bookings` when no booking rules exist. Expected business outcomes are `yard_closed`, `too_late`, `already_booked`, and `slot_full`; they are returned with `booked = false` and are not exceptions.
