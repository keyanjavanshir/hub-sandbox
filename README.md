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
```

## Run it

```bash
dotnet run --project service/Sandbox.Host --urls http://localhost:5080
```

Or, on a Multica issue: **Environments → + → Sandbox API** in the sidebar, then open its link.

## Try it

With the app running, each request shows one feature and the output to expect. Todos live in memory, so they reset on restart.

```bash
# Add a todo → 201 Created, with its id
curl -s -X POST localhost:5080/todos -H 'Content-Type: application/json' -d '{"title":"Buy milk"}'
# → {"id":"<guid>","title":"Buy milk","done":false}

# A blank title is rejected → 400 with a validation problem
curl -s -X POST localhost:5080/todos -H 'Content-Type: application/json' -d '{"title":" "}'
# → {..."status":400,"errors":{"Todo.TitleRequired":["A todo needs a title."]}}

# List todos → 200
curl -s localhost:5080/todos
# → [{"id":"<guid>","title":"Buy milk","done":false}]

# Mark a todo as done → 200; repeating the call returns the same result
curl -s -X POST localhost:5080/todos/<guid>/done
# → {"id":"<guid>","title":"Buy milk","done":true}

# Mark an unknown todo → 404 with a problem
curl -s -X POST localhost:5080/todos/00000000-0000-0000-0000-000000000001/done
# → {..."title":"No todo has this id.","status":404,"code":"Todo.NotFound"}
```
