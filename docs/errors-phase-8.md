# Phase 8 database error catalogue

`lb.place_bid` returns the stable reasons `auction_not_live`, `lot_closed`, `below_increment`, `already_leading`, `price_changed`, `deposit_insufficient`, `deposit_full`, `not_eligible`, `phone_not_verified`, `suspended`, and `terms_not_accepted`. Missing lot and other invariant violations raise PostgreSQL exceptions and are mapped by the shared problem middleware.

`lb.pause_auction` raises `auction % is %, not live`; `lb.resume_auction` delegates approval validation to `consume_approval`; `lb.decide_reserve` raises missing decision, missing consignor contact, or expired deadline errors.
