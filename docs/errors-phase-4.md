# Phase 4 database error catalogue

`lb.consume_approval` was read only as required and is not called by Phase 4. Its `P0001` messages are recorded here for later callers: missing approval, wrong type, wrong subject, non-approved status, already consumed, expired, and changed approved values.
