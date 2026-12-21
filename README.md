# Sandbox

## Prerequisites

.NET SDK 10 (`global.json`).

## Layout

| Path | Holds |
|---|---|
| `service/` | `Sandbox.Domain`, `.Application`, `.Infrastructure`, `.Contracts`, `.Host` |
| `tests/` | Test projects |
| `docs/` | [Conventions](docs/backend-conventions.md), [testing](docs/testing.md), [ADRs](docs/adr/) |

## Build and check

```bash
git config core.hooksPath .githooks   # once per clone
scripts/check.sh                      # restore, format, build with zero warnings, tests
dotnet run --project service/Sandbox.Host
```
