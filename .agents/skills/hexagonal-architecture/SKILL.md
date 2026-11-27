---
name: hexagonal-architecture
description: "Trigger: new feature, entity, use case, port, adapter, folder, layer, Core, composition root. Place .NET code in the hexagonal layers and screaming folders."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load before creating, moving or renaming code in `Source/`, or adding a feature, use case, port, adapter or application.

## Hard Rules

| Layer | Folder | Contains | May use |
| --- | --- | --- | --- |
| Domain | `Source/Domain/` | Entities, value objects, business rules (`Customer`) | Nothing else in the project |
| Application | `Source/Application/` | One class per use case (`CreateCustomerUseCase`) and its ports (`CustomerRepository`) | Domain |
| Adapters | `Source/Adapters/` | Port implementations and the adapters that run use cases, one folder per technology | Application, Domain |
| Settings | `Source/AppSettings.cs` | Reads `appsettings.json` | Everything |
| Composition root | `Source/Program.cs` | Loads settings, creates adapters and use cases, connects them | Everything |

- Dependencies point inwards. Domain and Application know nothing about databases, UIs, frameworks or user-visible texts; they report results with return values or their own types.
- An adapter never uses another adapter. An adapter that runs use cases calls a use case, never a repository or connection.
- Adapters receive use cases from outside (constructor). Only `Program.cs` creates use cases and adapters.
- Technology types and query languages stay in their adapter. Ports take and return domain types only.
- Name ports after what they provide (`CustomerRepository`) and implementations `<Technology><Port>` (`SqlServerCustomerRepository`).
- Settings and composition root get their own folder only when they need several files.

## Decision Gates

| Folder | Split into | When |
| --- | --- | --- |
| `Domain/`, `Application/` | Categories (`Offers`, `Customers`) | Always |
| `Application/<Category>/` | Use case folders (`CreateOffer/`) | More than 15 files |
| `Adapters/` | One folder per technology | Always |
| `Adapters/<Adapter>/` | Categories | More than 15 files |
| `Adapters/<Adapter>/<Category>/` | Use case folders | More than 15 files |

- Count only files directly in the folder. Files sharing the name before the first dot (`OfferList.razor`, `OfferList.razor.cs`) count as one; hidden files (`.gitkeep`) do not count. Domain categories and use case folders have no limit.
- A folder may split early. A split folder keeps at its root the files its subfolders share; an adapter root keeps files of no category, such as its settings type.
- `Domain/`, `Application/` and `Adapters/` hold only folders. Code used by several categories goes in `Shared`.
- Use case class `CreateOfferUseCase` lives in folder `CreateOffer/`.

Several applications: give each one its own folder with the same layers, and put shared code in `Core/` with the same layers. An application may use `Core` in the same direction as its own layers (its adapter only the `Core` adapter of the same technology). `Core` never uses an application, applications never use each other, and code goes to `Core` only when more than one application uses it.

## Execution Steps

1. Work inside out: domain type → port and use case → port implementation → adapter that runs the use case → wiring in `Program.cs`.
2. Add a hand-written fake for every new port (see `testing` skill).
3. Run the checks of the task size in `AGENTS.md`. When folders changed, include the architecture tests in `Tests/MyApp.Tests/Architecture/`, which fail on folder violations.

## Output Contract

Report the files added per layer and any folder split.
