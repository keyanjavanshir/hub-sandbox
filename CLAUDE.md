# Sandbox

.NET 10 backend, Clean Architecture with CQRS conventions. Built from the dev-hub profile `profile-dotnet`.

- **Check everything:** `scripts/check.sh` (restore, format, build with zero warnings, tests). Run it before every commit and quote its result.
- **Layout and code rules:** `docs/backend-conventions.md`.
- **Tests:** `docs/testing.md`. Work test-first with the `tdd` skill.
- **README:** when setup, commands, configuration, endpoints or behaviour change, update its *Run it* and *Try it* sections in the same change.
- **Decisions:** `docs/adr/`. Add an ADR for any decision that is hard to reverse.
- Don't edit `docs/backend-conventions.md` or `docs/testing.md`; propose changes on the issue.
- The analyzers, `.editorconfig` and the architecture tests enforce most rules: fix the code, never suppress a rule.
