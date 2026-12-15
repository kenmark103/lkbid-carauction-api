# M-Pesa outage runbook

1. Stop retries at the provider boundary; do not write payments directly.
2. Keep payment intents pending until the provider confirms their result.
3. Replay confirmed callbacks with the original receipt and checkout identifiers; the database is idempotent.
4. Reconcile the provider report before manually handling any exception.
