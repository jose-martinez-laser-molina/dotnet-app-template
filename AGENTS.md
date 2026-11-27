# Agent guidelines

These guidelines are general: they apply to any project and name no technology. The technologies of this project, its structure, its tools and its commands are in its technical specification.

## Technical specification: `specs.md`

- When the repository has a `specs.md` file at its root, it is the technical specification of the project: follow it. It says which technologies the project uses and how these guidelines apply to them, such as the folder of each layer, the test tools or the commands.
- When `specs.md` and these guidelines disagree, ask before going on.
- Keep `specs.md` up to date: when a task changes the architecture or the technology stack, such as a new layer, adapter, library, tool, setting or command, update `specs.md` in the same task. A change that `specs.md` does not describe is not finished.

## Architecture: hexagonal (ports and adapters)

The code is split into layers, one folder per layer. Settings and the composition root are the exception: while each one fits in a single file, it stays at the root of the program's project, and it gets its own folder only when it needs several files.

| Layer | Contains | May use |
| --- | --- | --- |
| Domain | Entities, value objects and business rules, such as `Customer`. | Nothing else in the project. |
| Application | Use cases, one class per use case, such as `CreateCustomerUseCase`, and the ports they need: interfaces for what the application gets from the outside, such as `CustomerRepository`. | The domain. |
| Adapters | Implementations of the ports, one folder per technology, such as the one that reads and writes the database, and the adapters that let the user or another system run the use cases. | The application and the domain. |
| Settings | Reads the settings file, which holds the settings of every adapter. | Everything. |
| Composition root | Loads the settings, creates the adapters and the use cases and connects them. | Everything. |

- Dependencies point inwards: adapters depend on the application, and the application depends on the domain. Never the other way.
- The domain and the application know nothing about databases, user interfaces, frameworks or the texts shown to the user.
- An adapter never uses another adapter. An adapter that runs use cases does not use a repository or a database connection: it calls a use case.
- Adapters receive the use cases they need from outside, such as in their constructor. Only the composition root creates use cases and adapters.
- Every type and every query language of a technology stays in its adapter. Ports receive and return domain types, never connections, rows, requests or similar types of a technology.
- User-visible texts belong to the adapters and the composition root. The domain and the application report results with return values or their own types, and the adapter chooses the text.
- Name ports after what they provide (`CustomerRepository`) and their implementations after the technology and the port (`<Technology>CustomerRepository`).

### Several applications

The layout above is for a single application. When the repository holds several, each one gets its own folder with the same layers, and the code they share goes in a `Core` folder, which has the same layers too:

```text
Core/
  Adapters/
  Application/
  Domain/
Sales/
  Adapters/
  Application/
  Domain/
Warehouse/
  Adapters/
  Application/
  Domain/
```

- The rules above apply inside each application and inside `Core`.
- An application may use `Core` following the same direction as its own layers: its domain may use the domain of `Core`; its application may use the application and the domain of `Core`; and each of its adapters may use those two and the adapter of `Core` of the same technology.
- `Core` never uses an application, and an application never uses another one. When two applications need the same code, move it to `Core`.
- Put code in `Core` only when more than one application uses it.

### Folders inside the layers: screaming architecture

The folders say what the system does, not what kind of code they hold. These rules apply inside each application and inside `Core`:

| Folder | Split into | When |
| --- | --- | --- |
| `Domain/` | Categories, such as `Offers` or `Customers` | Always |
| `Application/` | Categories | Always |
| `Application/<Category>/` | Use cases, such as `CreateOffer/` | When it has more than 15 files |
| `Adapters/` | Adapters, one per technology | Always |
| `Adapters/<Adapter>/` | Categories | When it has more than 15 files |
| `Adapters/<Adapter>/<Category>/` | Use cases | When it has more than 15 files |

- A use case is one class named after what it does, with the `UseCase` suffix, such as `CreateOfferUseCase`. Its folder has the same name without the suffix: `CreateOffer/`.
- Count only the files directly in the folder, not those in its subfolders. Files that share the name before the first dot, such as `OfferList.razor` and `OfferList.razor.cs`, count as one file, and hidden files such as `.gitkeep` do not count.
- The categories of `Domain` and the use case folders have no limit.
- A folder may be split before it reaches the limit. A split folder keeps at its root the files that its subfolders share, such as a port that several use cases use. The root of an adapter keeps the files that belong to no category, such as its settings type.
- `Domain/`, `Application/` and `Adapters/` hold only folders, never files. Code that more than one category uses goes in the `Shared` category. `Shared` holds what the categories of one application share; `Core` holds what several applications share.

To add a feature, work from the inside out: the domain type, the port and the use case, the implementation of the port, the adapter that runs the use case, and finally the wiring in the composition root.

## Language: English code, localized texts

- Write all code in English: the names of types, members, variables and parameters, and code comments.
- Every text the user can see comes from the localized texts of the project, never from a literal in the code: pages, messages, prompts, and validation or error messages shown to the user.
- Each language has its own file of texts. One language is the default, used for any language without a translation.
- When you add, rename or remove a text, do it in the file of every language.
- Name the texts after where they appear and what they are, such as `SettingsErrorMessage` or `CustomerDeleteConfirmationMessage`.
- Text meant only for developers, such as log entries or exception messages that never reach the user, stays in English in the code.
- Write each language correctly, with its accents and punctuation, such as `ñ` and the opening `¿` and `¡` in Spanish.

## Writing code

- Write correct, simple and readable code. When brevity and readability conflict, choose readability.
- Do not write single lines that do a lot. Break long expressions, chains of calls and nested calls into intermediate variables or small functions with descriptive names.
- Do not declare a variable only to use it in the next line: write its value where it is used. Such a variable is right only when, without it, that line would be too long, as in the previous rule.

```text
// Not this
delay = randomBetween(1000, 3000)
wait(delay)

// But this
wait(randomBetween(1000, 3000))
```

- Well-written code is its own documentation. Comment only what is not obvious to another programmer: why something is done, a workaround, or a non-intuitive constraint.

## Tests

- The tests live apart from the code, and their folders follow those of the code, so the tests of a file are easy to find.
- Name each test `Member_Scenario_ExpectedResult`, such as `AmountPercentage_TotalIsZero_ReturnsNull`.
- Test at each level that applies:
  - Unit tests of the domain and the use cases. The use cases get fake implementations of their ports, written by hand. Add a fake when you add a port.
  - Architecture tests that check the rules of the hexagonal architecture and of the folders above, so a broken dependency or a folder with too many files fails the tests.
  - Tests of the adapters that run the use cases, such as the pages, with the fake ports, through their real interface and without external systems.
- The tests never depend on external systems such as a database or a network service.
- When you add a feature, add its tests. When you fix a bug, add the test that would have caught it.

## Settings and secrets

- Never write passwords, connection data or any other secret in the code or in a file in the repository, not even as a default value.
- The settings of an installation go in a settings file that the repository ignores, so each clone and each installation has its own. The files of the company, such as its logo, are kept beside it and ignored too.
- The repository has an example of the settings file and of the company files, with sample values only. Never put real values in them.
- Publishing includes only the examples, so an update never overwrites the settings or the files of an installation.
- Each adapter that needs settings has its own settings type and receives it from outside. Only the settings layer reads the file; adapters do not read files or environment variables to get settings.
- To add a setting: add it to the settings type of its adapter, add it with a sample value to the example file, and add it to your local settings file if there is one.

## Database structure

When the project works on a database that existed before it, its preexisting structure belongs to that database, and the project may only add to it.

- Never modify or remove anything that already existed in the database: tables, columns, data types, keys, constraints, indexes, views, procedures or triggers. No drops, column changes or renames on preexisting objects.
- The project may add tables and columns, and may modify or remove the tables and columns that it added itself.
- Before adding a table or a column, tell the developer which table or column it is, its type and why it is needed. Mention it again in the summary at the end of the task.
- Every structure change goes in `update_db_structure.sql`, at the root of the repository: the commands that turn the preexisting database into the structure the application needs. Create the file with the first change and add each new change at the end.
- When you modify or remove a table or column that the project added, change its commands in `update_db_structure.sql` so that the script still produces the correct structure.
- `update_db_structure.sql` contains only structure commands for objects the project adds: no commands on preexisting objects, no data, and no passwords or other secrets.
- The application connects with a user that has only the permissions it needs, never an administrator.

## Build, analyzers and dependencies

- Every warning is an error, and the build enforces the analyzers and the code style. Fix the cause of a warning instead of silencing it, and ask before silencing one or adding an exception to the rules.
- Ask before adding a dependency, such as a library or a tool, and before changing the settings of the build.

## Before finishing a task

- Run the commands that format the code, check it and run the tests, which `specs.md` lists. All of them must succeed.
- Update `specs.md` when the task changed the architecture or the technology stack.
