# Tamp.Vite

Vite + Vitest CLI wrapper for [Tamp](https://github.com/tamp-build/tamp).

| Package | Vite | Vitest | Status |
|---|---|---|---|
| [`Tamp.Vite.V5`](src/Tamp.Vite.V5) | 5.x | 1.x | preview |

Requires `Tamp.Core ≥ 1.0.3`.

## Why both in one package

Vitest 1.x runs on Vite 5. Per ADR 0002 the V-pin tracks the headline
tool (Vite), and Vitest gets a sub-namespace.

## Supported versions

Vite 5.x and Vitest 1.x. The flags were checked against Vite 5.0.0, 5.4.10
and 5.4.21, and Vitest 1.0.0, 1.6.0 and 1.6.1. The arguments `Typecheck`
emits also work on Vitest 2.1, 3.2, 4.1 and 5.1; the other verbs were not
checked on those majors.

## Install

```xml
<PackageVersion Include="Tamp.Vite.V5" Version="0.1.0" />
```

```xml
<PackageReference Include="Tamp.Vite.V5" />
```

## Verbs

### `Tamp.Vite.V5.Vite`

| Verb | Notes |
|---|---|
| `Dev` | Dev server. `--host`, `--port`, `--strictPort`, `--open`, `--cors`. No `--https`: Vite 5 removed it, so configure HTTPS in the vite config. |
| `BuildProject` | Production build. `--outDir`, `--assetsDir`, `--ssr`, `--sourcemap`, `--minify`, `--manifest`, `--ssrManifest`, `--emptyOutDir`, `--watch`, `--target`. One target only: for several, set `build.target` in the vite config. |
| `Preview` | Local preview of `dist/`. |
| `OptimizeDeps` | Force pre-bundle of deps. |
| `Raw` | Escape hatch. |

Common flags (all verbs): `--config`, `--mode`, `--base`,
`--logLevel`, `--clearScreen` / `--no-clearScreen`,
`--debug [category]`, `--filter`. `--force` goes to `Dev` and
`OptimizeDeps` only; Vite rejects it on the other verbs.

### `Tamp.Vite.V5.Vitest`

| Verb | Notes |
|---|---|
| `Run` | Single-shot test run. Pattern via `--testNamePattern`, `--changed [since]`, positional file patterns. |
| `Watch` | Interactive mode. `--ui`, `--api [port]`. |
| `Related` | Run only tests related to given files. |
| `Bench` | Benchmark mode. |
| `Typecheck` | Single run with type checking: `run --typecheck`, or `run --typecheck.only` with `SetOnly()` to leave the regular tests out. |
| `Raw` | Escape hatch. |

Common flags (all verbs): `--config`, `--root`, `--dir`, `--mode`,
`--silent`, `--bail`, `--pool`, repeated `--reporter`, `--outputFile`,
`--passWithNoTests`, `--logHeapUsage`, `--coverage` /
`--coverage.provider` / `--coverage.reporter` (repeatable) /
`--coverage.reportsDirectory`.

`Typecheck` needs TypeScript. Vitest 1.x starts `tsc` from `PATH`, so a
TypeScript that is only installed in the project is not found unless
`node_modules/.bin` is on `PATH`; the run then ends with a bare
"Typecheck Error". Add the folder with `SetEnv("PATH", ...)` if you do not
start your build through `npm` or `npx`.

## Quick example — HoldFast frontend CI

```csharp
using Tamp;
using Tamp.Vite.V5;

[NuGetPackage("vite", UseSystemPath = true)]
readonly Tool ViteTool = null!;

[NuGetPackage("vitest", UseSystemPath = true)]
readonly Tool VitestTool = null!;

Target Build => _ => _.Executes(() =>
    Vite.BuildProject(ViteTool, s => s
        .SetMode("production")
        .SetOutDir("dist")
        .SetEmptyOutDir(true)
        .SetSourcemap("hidden")
        .SetWorkingDirectory(RootDirectory / "frontend")));

Target Test => _ => _.Executes(() =>
    Vitest.Run(VitestTool, s => s
        .SetCoverage()
        .SetCoverageProvider("v8")
        .AddCoverageReporter("text")
        .AddCoverageReporter("lcov")
        .AddReporter("default")
        .AddReporter("junit")
        .SetOutputFile("junit=./TestResults/junit.xml")
        .SetWorkingDirectory(RootDirectory / "frontend")));
```

## Releasing

See [MAINTAINERS.md](MAINTAINERS.md).

## Settings authoring style

Examples above use the fluent `Set*`-chain shape. Every wrapper verb also accepts a `new XxxSettings { ... }` object-init form — both produce identical `CommandPlan`s. The fluent shape stays canonical in docs and the `tamp init` template; opt into object-init scaffolding via `tamp init --settings-style=init`.

See [Build Script Authoring → Two authoring styles](https://github.com/tamp-build/tamp/wiki/Build-Script-Authoring#two-authoring-styles-for-wrapper-calls-120) on the wiki for the side-by-side comparison.
