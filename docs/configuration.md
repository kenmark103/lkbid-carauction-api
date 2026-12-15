# Configuration reference

Required per-host settings:

- `ConnectionStrings__Database`: host-specific PostgreSQL login (`leakeybid_app`, `leakeybid_backoffice`, or `leakeybid_worker`).
- `Security__EncryptionKey`: base64-encoded 32-byte AES-GCM key.
- `Security__HmacPepper`: base64-encoded server-side HMAC-SHA256 pepper.
- `Daraja__CallbackToken`: callback authentication token for the worker.
- `Media__Root`: private local media root for development.

The development database is exposed on host port `55432`; override with `LEAKEYBID_PG_PORT`.
