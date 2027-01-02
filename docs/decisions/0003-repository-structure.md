# 0003 · Repository structure

DW-005 · Phase 0.5 approved after local review.

## Decision

Keep one Git repository with separate build roots. A change to a response contract can travel with its controller, React consumer and regression tests in one review. Separate repositories would require coordinating versions across those changes. A single build system would couple two independent toolchains.

## Current layout

```text
DealWise/
├── global.json                  .NET SDK selection
├── .nvmrc                       Node.js baseline
├── backend/
│   ├── DealWise.slnx            Visual Studio and dotnet entry point
│   ├── Directory.Build.props    Shared project settings
│   ├── src/
│   │   ├── DealWise.Api/               HTTP contracts and startup
│   │   ├── DealWise.Application/       Use cases and abstractions
│   │   ├── DealWise.Domain/            Business rules
│   │   └── DealWise.Infrastructure/    Persistence and integrations
│   └── tests/
│       ├── DealWise.UnitTests/
│       └── DealWise.IntegrationTests/
├── frontend/
│   ├── package.json             npm commands and supported versions
│   ├── src/
│   │   ├── app/                 Application composition, layouts and store
│   │   ├── features/system/     Connection page, API query and page tests
│   │   ├── shared/              Transport, UI primitives and utilities
│   │   └── styles/              Global styles
│   └── tests/                   Test setup and tooling checks
├── database/                    Data ownership and design guidance
└── docs/
    ├── ROADMAP.md
    ├── decisions/               Numbered architecture decisions
    └── development/             Setup, standards and acceptance records
```

## Adding a feature

1. Start with the observable workflow and its acceptance cases. Use one capability name across layers, following the [naming conventions](../development/standards.md).
2. Follow the [backend boundaries](0001-backend-architecture.md). Add types only in projects where the feature needs behaviour. Keep domain policy tests in UnitTests and HTTP or persistence checks in IntegrationTests.
3. Follow the [frontend boundaries](0002-frontend-architecture.md). Keep page tests beside the page. Promote a component to shared UI when reuse or a design standard warrants it.
4. Follow the [database guide](../../database/README.md) for approved persistence changes. Update affected guides and tests alongside the implementation.

## Growth and maintenance

Keep the solution under backend so its build settings stay scoped to .NET. Commit NuGet and npm lockfiles with dependency changes. Review runtime baselines together with the [local setup guide](../development/local-setup.md).

Create directories when they have a first use. Reserve root `scripts/` for repeatable cross-project PowerShell tasks. Keep single-project commands in their existing toolchain. GitHub templates belong under `.github/` after workflow review. Keep local experiments outside application imports, solution membership and test discovery.
