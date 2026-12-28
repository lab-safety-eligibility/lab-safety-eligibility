#!/usr/bin/env bash
set -euo pipefail

dotnet format whitespace LabSafety.sln --verify-no-changes --no-restore
dotnet list package --vulnerable --include-transitive
