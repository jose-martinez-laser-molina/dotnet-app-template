# Agent guidelines

This is a .NET application written in C#. The project does not use Windows Forms or Firebird yet: the guidelines about them apply once it does.

## Architecture: hexagonal (ports and adapters)

The code is split into layers, one folder per layer:

| Folder | Contains | May use |
| --- | --- | --- |
| `src/domain/` | Entities, value objects and business rules, such as `Customer`. | Nothing else in the project. |
| `src/application/` | Use cases, such as `CustomerService`, and the ports they need: interfaces for what the application gets from the outside, such as `ICustomerRepository`. | `src/domain/` |
| `src/adapters/firebird/` | Implementations of the ports that read and write the Firebird database, such as `FirebirdCustomerRepository`. | `src/application/`, `src/domain/` |
| `src/adapters/winforms/` | Forms that let the user run the use cases, such as `MainWindow`. | `src/application/`, `src/domain/` |
| `AppSettings.cs` | Reads `appsettings.json`, which holds the settings of every adapter, such as `FirebirdSettings`. | Everything. |
| `Program.cs` | The composition root: loads the settings, creates the adapters and the use cases and connects them. | Everything. |

- Dependencies point inwards: adapters depend on the application, and the application depends on the domain. Never the other way.
- `src/domain/` and `src/application/` know nothing about Windows Forms, Firebird or `Strings`. The implicit usings make Windows Forms types available everywhere, so take care not to use them there.
- An adapter never uses another adapter. A form does not use `FirebirdDatabase` or a repository: it calls a use case.
- Forms receive the use cases they need in their constructor. Only `Program.cs` creates use cases and adapters.
- SQL and every Firebird type stay in `src/adapters/firebird/`. Ports receive and return domain types, never `FbConnection`, `DataTable` or similar.
- User-visible texts belong to `src/adapters/winforms/`. The domain and the application report results with return values or their own types, and the form chooses the text from `Strings`.
- Name ports after what they provide (`ICustomerRepository`) and their implementations after the technology and the port (`FirebirdCustomerRepository`).

### Several applications

The layout above is for a single application. When the repository holds several, each one gets its own subfolder of `src/` with the same layers, and the code they share goes in `src/core/`, which has the same layers too:

```text
src/
  core/
    adapters/
    application/
    domain/
  sales/
    adapters/
    application/
    domain/
  warehouse/
    adapters/
    application/
    domain/
```

- The rules above apply inside each application and inside `src/core/`.
- An application may use `src/core/` following the same direction as its own layers: its domain may use `src/core/domain/`; its application may use `src/core/application/` and `src/core/domain/`; and each of its adapters may use those two and the `src/core/` adapter of the same technology, such as `src/core/adapters/firebird/`.
- `src/core/` never uses an application, and an application never uses another one. When two applications need the same code, move it to `src/core/`.
- Put code in `src/core/` only when more than one application uses it.

To add a feature, work from the inside out: the domain type in `src/domain/`, the port and the use case in `src/application/`, the port implementation in `src/adapters/firebird/`, the form in `src/adapters/winforms/`, and finally the wiring in `Program.cs`.

## Language: English code, localized UI

- Write all code in English: the names of types, members, variables, parameters and controls, and code comments.
- Every text the user can see comes from the `Strings` class, never from a literal in the code: window titles, labels, button and menu text, tooltips, message boxes (text and caption), and validation or error messages shown on screen. The build enforces this with CA1303.
- `Strings` is generated on build from `resources/Strings.resx`. Do not add a `Strings.Designer.cs`.
- `resources/Strings.resx` holds the Spanish texts, which are also used for any language without a translation. Each other language has its own file, such as `resources/Strings.en.resx`.
- When you add, rename or remove a key, do it in every `Strings*.resx` file.
- Name keys after where the text appears and what it is: window or control, element, then purpose, such as `MainWindowTitle`, `CustomersWindowDeleteButtonText` or `CustomersWindowDeleteConfirmationMessage`.
- Text meant only for developers, such as log entries or exception messages that never reach the screen, stays in English in the code.
- Write correct Spanish in `Strings.resx`, with accents, `ñ` and the opening `¿` and `¡`.

```csharp
private void OnDeleteCustomerButtonClick(object? sender, EventArgs e)
{
    DialogResult answer = MessageBox.Show(
        this,
        Strings.CustomersWindowDeleteConfirmationMessage,
        Strings.CustomersWindowDeleteConfirmationCaption,
        MessageBoxButtons.YesNo);

    if (answer == DialogResult.Yes)
    {
        DeleteSelectedCustomer();
    }
}
```

## Writing code

- Write correct, simple and readable code. When brevity and readability conflict, choose readability.
- Do not write single lines that do a lot. Break long expressions, LINQ chains and nested calls into intermediate variables or small methods with descriptive names.
- Well-written code is its own documentation. Comment only what is not obvious to another programmer: why something is done, a workaround, or a non-intuitive constraint.

## Windows Forms

- Forms go in `src/adapters/winforms/`.
- Build forms in code. The project does not use the Windows Forms Designer, so do not add `.Designer.cs` files or a `.resx` file per form. Texts go in `resources/Strings*.resx`.
- Name controls after their purpose, ending in the control type: `saveButton`, `customerNameTextBox`. Do not use generic names such as `button1`.
- Name event handlers `On` + control + event, such as `OnSaveButtonClick`.
- Keep a control in a field only when an event handler needs it, and dispose those fields in an override of `Dispose(bool)` (CA2213).
- Do not use `ConfigureAwait(false)` in forms: code after an `await` must return to the UI thread.

## Settings and secrets

- Never write passwords, connection data or any other secret in the code or in a file in the repository, not even as a default value.
- Settings go in `appsettings.json`, which the build copies next to the executable. Git ignores it and the template excludes it, so each clone and each installation has its own.
- `appsettings.example.json` is in the repository and shows the format with sample values. Never put real values in it.
- Each adapter that needs settings has its own type, such as `FirebirdSettings`, and receives it in its constructor. Only `AppSettings` reads the file; adapters do not read files or environment variables to get settings.
- To add a setting: add the property to the adapter's settings type (or a new type to `AppSettings`), add the setting with a sample value to `appsettings.example.json`, and add it to your local `appsettings.json` if there is one.

## Firebird

- Database access goes in `src/adapters/firebird/`. `FirebirdDatabase` receives `FirebirdSettings` and creates connections; each repository opens and disposes its own connection with `await using`.
- Connect with a Firebird user that has only the permissions the application needs, never `SYSDBA`.
- Pass values with command parameters (`@id`), never by concatenating them into the SQL text.
- Use `ConfigureAwait(false)` on every `await` in `src/adapters/firebird/`: this code never touches the UI.

## Build and analyzers

- Every warning is a build error, and the build enforces the analyzers and the code style in `.editorconfig`. Fix the cause of a warning instead of silencing it, and ask before adding `#pragma warning disable`, `[SuppressMessage]` or new exceptions to `.editorconfig`.
- Folders are not part of the namespace: every file uses the root namespace (`namespace MyApp;`). A `MyApp.Application` namespace would hide the Windows Forms `Application` class.
- Ask before adding NuGet packages or changing settings in the `.csproj`.

## Commands

```shell
dotnet tool restore   # once per clone: installs CSharpier and run-script
move appsettings.example.json appsettings.json   # once per clone: then fill in the real values
dotnet r format       # format the code with CSharpier
dotnet r lint         # check style and analyzers, then build with warnings as errors
```

Before finishing a task, run `dotnet r format` and then `dotnet r lint`. Both must succeed.
