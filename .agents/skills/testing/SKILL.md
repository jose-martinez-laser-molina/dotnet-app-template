---
name: testing
description: "Trigger: test, unit test, fake, architecture test, bug fix, xUnit. Write xUnit v3 tests that mirror Source and never use external systems."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load when adding a feature, fixing a bug, adding a port, or writing or changing tests.

## Hard Rules

- Tests live in `Tests/MyApp.Tests/`, with folders that mirror `Source/`.
- Name each test `Member_Scenario_ExpectedResult`, such as `AmountPercentage_TotalIsZero_ReturnsNull`.
- Tests never depend on external systems such as a database or a network service.
- Use cases get hand-written fakes of their ports, never a mocking library. Add a fake with every new port.
- A new feature brings its tests; a bug fix brings the test that would have caught it.

## Decision Gates

| Code under test | Test kind |
| --- | --- |
| Domain type or use case | Unit test, with fake ports |
| Layer dependency or folder rule | Architecture test in `Tests/MyApp.Tests/Architecture/` |
| Adapter that runs use cases (page, CLI, API) | Test through its real interface, with fake ports |

## Execution Steps

1. Write the test with xUnit v3 (`[Fact]`, `[Theory]`, `Assert`).
2. Run the tests that the task size in `AGENTS.md` requires: related tests with `dotnet test --filter-namespace "MyApp.Tests.<Folder>*"`, or all of them with `dotnet r test` (Microsoft.Testing.Platform, selected in `global.json`).

## Output Contract

List the tests added and the result of the tests run.
