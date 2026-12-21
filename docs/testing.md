# Testing

Tests protect behaviour that would hurt if it broke. There is no coverage target. Every test must be able to fail.

## Tiers

| Tier | Project | Subject | Real | Faked |
|---|---|---|---|---|
| Unit | `tests/<Product>.Application.Tests` (and `.Domain.Tests`) | Domain rules, handlers, validators | Domain, Application | every port, with hand-written fakes |
| Integration | `tests/<Product>.Integration.Tests` | Port implementations against real technology: database, files | Infrastructure | the clock, external systems (a fake server) |
| System | `tests/<Product>.System.Tests` | The Host through `WebApplicationFactory<Program>` | everything | external systems |
| Architecture | `tests/<Product>.Architecture.Tests` | The dependency rule and folder rules | assemblies | nothing |

Write each test at the **lowest tier that can catch the defect**: a rule in a value object → Domain; a decision across ports (ordering, validation, rollback) → Application with fakes; behaviour that depends on SQL, transactions or files → Integration; wiring that only exists when the Host runs (DI, routes, middleware) → System, one per critical flow, not one per route.

A test project is created with its first test, and a folder only when it holds a file.

## Rules

- **Naming:** classes `<Subject>Tests`; methods `<Action>_<Condition>_<Outcome>`, e.g. `Create_WhenTitleIsEmpty_ReturnsValidationError`. One behaviour per test; arrange, act and assert separated by blank lines; no loops or branches.
- **Public surface only:** test through public interfaces and the public DI modules. No `InternalsVisibleTo` without an ADR.
- **Fakes, not mocks:** small, state-based fakes in a shared `tests/<Product>.Testing/Fakes/` project. Assert on state and results, not on calls. No mocking library and no FluentAssertions without an ADR. Use plain xUnit asserts.
- **Determinism:** time from a fake clock, no sleeps (poll with a timeout), servers on port 0, a fresh state folder per test, never real external systems, never the developer's own state or secrets.
- **Mutation proof:** before a new test counts, break the invariant it guards, run only that test and see it fail with a clear message, then revert. Note the mutation in the PR description.

## Running

xUnit v3 on Microsoft.Testing.Platform (`global.json`). `scripts/check.sh` runs everything. One project: `dotnet test --project tests/<Project>`.
