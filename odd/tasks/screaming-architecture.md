Objective: screaming architecture folder rules for projects created from the template, enforced by tests.
Branch: master (the user works on master, no branches). Delivery: work-unit commits on master. Test runner: xUnit v3 (`dotnet test`).

## Specs

- S1: "La carpeta Application se dividrá siempre en carpetas de categoría (Offers, Customers, Orders, etc)". A category folder with more than 15 files is split into use-case folders. The layer root holds no files.
- S2: "La carpeta Adapters se dividirá siempre en carpetas por adaptador". An adapter folder with more than 15 files is split into category folders; a category folder of an adapter with more than 15 files is split into use-case folders. User simplification: "ya no se tendrá en cuenta el número de casos de uso ni el número categorías, solo el número de archivos". Files that belong to no category stay at the root of the adapter.
- S3: "La carpeta de Domain se dividirá siempre en carpetas de categoría." Domain categories have no file limit.
- S4: Use cases: one class per use case with the `UseCase` suffix (`CreateOfferUseCase`); its folder is named after the use case without the suffix (`CreateOffer/`). Convention only, not tested.
- S5: Counting: only the files directly in the folder, grouped by base name (the part before the first dot); dotfiles such as `.gitkeep` do not count.
- S6: One direction only: splitting is required above 15 files; splitting earlier is allowed. A split folder may keep shared files at its root.
- S7: The limit applies only to `Application/<Category>`, `Adapters/<Adapter>` and `Adapters/<Adapter>/<Category>`; not to `Domain/<Category>` or use-case folders.
- S8: Layer roots (`Domain/`, `Application/`, `Adapters/`) hold no files. Types used by more than one category go in the `Shared` category. `Core` is shared between applications; `Shared` is shared between categories inside a layer.
- S9: The test finds every `Domain`, `Application` and `Adapters` folder under `Source/` (case-insensitive) and applies the rules inside each application and `Core`.
- S10: Renames: `src` -> `Source`; `domain`, `application`, `adapters` -> `Domain`, `Application`, `Adapters`.
- S11: Option B: the `.csproj` moves to `Source/`; `Settings/` and `CompositionRoot/` are folders; no `.cs` files at the repository root; `appsettings.json` stays at the repository root and is copied to the output root. A solution file builds both projects.
- S12: "cuando se hace publish appsettings.json va en la raíz del proyecto" / "Correcto, se copia el appsettings.example.json": publishing includes `appsettings.example.json` at the publish root and never `appsettings.json`.
- S13: Tests with xUnit v3 in `Tests/MyApp.Tests/`: the rule logic tested with fake folder trees, plus a test that applies it to the real `Source/`.
- S14: Docs: AGENTS.md gets the rules, `CustomerService` example becomes `CreateCustomerUseCase`, and the `Core` vs `Shared` difference; README.md gets the new paths and commands.

## Tasks

- [x] T1 (S10, S11, S12): restructure to option B, solution, Directory.Build.props, publish settings. Route: inline. Evidence: lint OK, start OK, publish ships only appsettings.example.json, localized error text still found.
- [x] T2 (S1-S3, S5-S9, S13): test project and folder rule tests. Route: inline. Evidence: RED 8 failed / 8 passed with the empty rule; GREEN 16/16; probe file in Source/Domain makes the real Source test fail. CA1707 disabled only for `Tests/**.cs` (user decision); probe confirms it still fires in Source. format, lint and test pass.
- [x] T3 (S4, S8, S14): AGENTS.md and README.md. Route: inline. Evidence: generated project from an isolated template hive builds, 16/16 tests pass, no MyApp left, odd/ and .atl/ excluded.

## Log

- L1 (2026-11-27): "Me gustaría implementar la arquitectura scream para los proyectos que usen esta plantilla. Para ello: La carpeta Application se dividrá siempre en carpetas de categoría (Offers, Customers, Orders, etc) Si la carpeta de categoría tiene más 15 archivos y más de 1 caso de uso, entonces se dividirá esa carpeta de categoría por casos de uso. La carpeta Adapters se dividirá siempre en carpetas por adaptador y cada carpeta se dividirá en carpetas de categoría si: la carpeta tiene más de 15 archivos y si alguna categoría tiene asociada más de 1 archivo. Si la carpeta de categoría tiene más de 15 archivos y más de 1 caso de uso se dividirá en casos de uso. La carpeta de Domain se dividirá siempre en carpetas de categoría. Me gustaría que implementara esta decisión en tests, ¿se pueden implementar los tests ya o habría que escribirlos una vez se use la plantilla?"
- L2: Decisions agreed point by point in conversation, captured in S1-S14. Verified that the current `dotnet publish` ships the real `appsettings.json` and not the example, which contradicts AGENTS.md; S12 fixes it.
- L3: User: "No crees ramas, trabajo sobre main" and "No hagas commit al terminar". No branch, no commits.
- L4: xUnit v3 4.x needs Microsoft.Testing.Platform on the .NET 10 SDK: global.json selects it, so Microsoft.NET.Test.Sdk and xunit.runner.visualstudio are not needed.
- L5: User: "Vamos a dejarlo en la raíz". `Program.cs` and `AppSettings.cs` live at the root of `Source/` (S11 updated by this entry): no `CompositionRoot/` or `Settings/` folders until they need several files; AGENTS.md states the exception.
- L6: User: "Desactiva CA1707 solo en los tests" and "Pasa los comentarios de .editorconfig a inglés". Done. Feature complete, left uncommitted as requested.
