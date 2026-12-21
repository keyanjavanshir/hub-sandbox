#!/usr/bin/env bash
# The one check command: pre-commit, agents and CI all run this.
set -euo pipefail
cd "$(dirname "$0")/.."

# Agents build on a laptop inside WSL: don't leave MSBuild nodes and the compiler server running afterwards.
export MSBUILDDISABLENODEREUSE=1
trap 'dotnet build-server shutdown > /dev/null 2>&1 || true' EXIT

dotnet restore --locked-mode --verbosity quiet
dotnet format --verify-no-changes --no-restore --verbosity quiet
dotnet build --no-restore --configuration Release -warnaserror --verbosity quiet -clp:ErrorsOnly
dotnet test --no-build --configuration Release

echo "checks passed"
