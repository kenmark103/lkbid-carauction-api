# Auction-day runbook

1. Confirm PostgreSQL, all three hosts, worker health, and `audit.verify()` are clean.
2. Confirm the settings version and auction rules are published before bidding opens.
3. Monitor callback failures, bid rejection reasons, and outbox backlog.
4. If an auction pauses, record the incident reason and require the configured second approval to resume.
5. After close, confirm all lots have terminal states and run `finish_auction`.
