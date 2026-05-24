#!/usr/bin/env bash
set -euo pipefail

dotnet ef migrations add InitialCreate \
  --project backend/src/PbxManager.Persistence/PbxManager.Persistence.csproj \
  --startup-project backend/src/PbxManager.Api/PbxManager.Api.csproj \
  --output-dir Migrations
