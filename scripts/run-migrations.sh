#!/usr/bin/env sh
set -eu
dotnet run --project src/LeakeyBid.Infrastructure/Migrations/MigrationRunner.csproj -- "$@"
