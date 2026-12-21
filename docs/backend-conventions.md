# Backend conventions

Rules for all .NET code in this repository. The analyzers, `.editorconfig` and `tests/*.Architecture.Tests` enforce the mechanical ones; this file holds the rest and is what code review checks against.

## Layers and the dependency rule

| Project | Holds | References |
|---|---|---|
| Domain | Entities, value objects, typed IDs, domain rules and events. Pure: no packages, no I/O | none |
| Application | Commands, queries, handlers, validators, and ports (interfaces) | Domain, Contracts |
| Infrastructure | Port implementations: database, files, external systems | Application, Domain |
| Contracts | API request and response DTOs, nothing else | none |
| Host | Composition root, endpoints, middleware, background services | Application, Infrastructure, Contracts |

Inner layers never reference outer ones. Only the Host composes layers. Ports live in Application; their implementations live in Infrastructure.

## Folders

- Each project root holds only its `.csproj`, `DependencyInjection.cs` (`Program.cs` in Host) and folders.
- Name a folder after what it contains. No `Helpers`, `Utils`, `Misc` or `Shared` folders, and no empty folders.
- Application: one folder per feature; use cases in `<Feature>/Commands/<UseCase>/` and `<Feature>/Queries/<UseCase>/`, holding only the command or query, its handler and its validator. Ports in `Abstractions/<Concern>/`.
- Infrastructure: one folder per technical concern (`Persistence/`, `Time/`, one per external system).
- Host: `Endpoints/` (one file per feature area), `Middleware/`. `Program.cs` stays short.

## Naming and files

- One public type per file, named after the type. Namespaces follow folders. File-scoped namespaces, usings outside.
- Suffixes: `Command`, `Query`, `Handler`, `Validator`, `Repository` (write side), `ReadModel` (query side), `Gateway` (external system). Contracts types end in `Request`, `Response` or `Dto`. Interfaces start with `I`.
- Fields `_camelCase`, static fields `s_camelCase`, constants PascalCase, tabs.
- Types are `internal sealed` unless another project needs them.

## Commands, queries and results

- A command changes state; a query reads. Each is a record with only the data the use case needs.
- Handlers are async, take a `CancellationToken` and are resolved directly by the endpoint. No mediator; handlers never call other handlers.
- Expected failures (not found, validation, conflict) return a `Result` or `Result<T>` with an `Error` (code, message, type). Exceptions are only for faults: I/O errors, bugs, broken invariants. The Host maps results to HTTP status codes.
- Time comes from an injected clock port, never `DateTime.Now`.
- Add a pipeline (validation, unit of work, audit) only when a use case needs it, and record it in an ADR.

## Clean code

- Small classes with one reason to change; small methods at one level of abstraction, callers above callees.
- Intention-revealing names, no abbreviations, no boolean flag arguments (split the method or use an enum).
- Depend on ports; inject through constructors; no service locator outside the composition root.
- No comments: let names explain. No dead code, no speculative members.

## Adding a use case

1. Domain: add or extend the behaviour, returning `Result` for rule violations.
2. Contracts: add the request and response DTOs if the route is new.
3. Application: create `<Feature>/Commands/<UseCase>/` (or `Queries/`) with the command, handler and, when input needs checking, the validator. Add only the port members this use case needs.
4. Infrastructure: implement the port members and register them in `DependencyInjection.cs`.
5. Host: map the route in `Endpoints/<Feature>Endpoints.cs`; bind, call the handler, map the `Result`.
6. Verify: `scripts/check.sh`.
