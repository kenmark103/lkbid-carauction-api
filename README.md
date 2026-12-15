# LeakeyBid

Thin .NET 10 API and worker layer over the PostgreSQL auction schema.

See [`docs/implementation-plan.md`](docs/implementation-plan.md) for the phase-by-phase implementation contract and [`docs/build.md`](docs/build.md) for the source build plan.

Local PostgreSQL uses host port `55432` to avoid clashes with other projects:

```powershell
docker compose up -d postgres
```
