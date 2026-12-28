# Changelog

All notable changes to **Tamp.Vite** are recorded here. Format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/); this repo uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.2.1] - 2026-12-28 - Vitest.Typecheck works, and no flag that Vite 5 rejects

### Fixed

- **`Vitest.Typecheck` failed on every Vitest 1.x** (#20). It emitted `vitest typecheck`, a command Vitest 1.0 removed; what is left of it only throws. It now emits `vitest run --typecheck`, or `vitest run --typecheck.only` with `SetOnly()`.

  Every call was affected, so there is no working build to break. Without `SetOnly()` your regular tests run too, next to the type tests. Vitest 1.x looks for `tsc` on `PATH`: if a run ends with a bare "Typecheck Error", add `node_modules/.bin` to `PATH` (see the README).

- **`Vite.BuildProject` with two targets built for the last one only** (#21). Vite keeps only the last of a repeated `--target`, without a warning, and has no list form on the command line. Two different targets now throw `InvalidOperationException` when the plan is built.

  If you get that exception after upgrading, your bundle was transpiled for the last target only. Set `build.target` to an array in the vite config and drop the `AddTarget` calls.

- **`SetForce()` made `BuildProject` and `Preview` fail** (#21) with ``Unknown option `--force` `` (`BuildProject` from Vite 5.1). The flag now goes to `Dev` and `OptimizeDeps` only, the verbs that have it.

- **`SetHttps()` made `Dev` and `Preview` fail** (#21) with ``Unknown option `--https` ``. Vite 5 removed the flag. `Https` and `SetHttps` are now marked obsolete, and using them throws with a message that says what to do instead: set `server.https` or `preview.https` in the vite config, or use `@vitejs/plugin-basic-ssl`.

## [0.2.0] - 2026-11-20 - .NET 11 in, .NET 8 and .NET 9 out

### Changed

- **Multi-targets `net10.0;net11.0`** instead of `net8.0;net9.0;net10.0` ([ADR 0015](https://github.com/tamp-build/tamp/blob/main/docs/adr/0015-target-framework-strategy.md)). .NET 11 shipped 2026-11-10 and .NET 8 and .NET 9 reached end of support the same day; the rule is to add a TFM the day a release ships and drop one the day Microsoft ends its support. `global.json` pins SDK 11.0.100.

  **If you target `net8.0` or `net9.0`, stay on the previous version** — this one carries no assets your project can resolve.

- **`Tamp.*` pinned to 1.21.0**, which carries a SARIF fix worth knowing about if this project's output is read as evidence: before 1.21.0, a SARIF result whose scanner omitted `level` was read as `none` — the least severe value — instead of the declared `warning`, on every runtime before net11 ([tamp#166](https://github.com/tamp-build/tamp/issues/166)).

- **Publishing moved to nuget.org trusted publishing (OIDC).** The `tamp_nuget_api_key` org secret expired 2026-11-01 along with every other pre-2026-08-17 nuget.org key. The publish job now mints a short-lived key from its own OIDC token, so there is no long-lived credential to rotate or leak.

## [0.1.2] — 2026-09-27

### Added

- Package now ships XML documentation files (`.xml`) alongside the assembly, so consumers get IntelliSense and API docs. (Mirrors [tamp-build/tamp#3](https://github.com/tamp-build/tamp/pull/50).)


## [0.1.1]

### Added
- Object-init overloads on every Vite wrapper (TAM-161 satellite fanout).

## [0.1.0]

Initial Tamp.Vite + Vitest wrapper release.
