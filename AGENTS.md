# Agent guidelines

This is a Windows desktop application written in C# with Windows Forms.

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

- Build forms in code. The project does not use the Windows Forms Designer, so do not add `.Designer.cs` files or a `.resx` file per form. Texts go in `resources/Strings*.resx`.
- Name controls after their purpose, ending in the control type: `saveButton`, `customerNameTextBox`. Do not use generic names such as `button1`.
- Name event handlers `On` + control + event, such as `OnSaveButtonClick`.
- Do not use `ConfigureAwait(false)` in forms: code after an `await` must return to the UI thread.

## Build and analyzers

- Every warning is a build error, and the build enforces the analyzers and the code style in `.editorconfig`. Fix the cause of a warning instead of silencing it, and ask before adding `#pragma warning disable`, `[SuppressMessage]` or new exceptions to `.editorconfig`.
- The `sources/` folder is not part of the namespace: files in `sources/` use the root namespace (`namespace MyApp;`).
- Ask before adding NuGet packages or changing settings in the `.csproj`.

## Commands

```shell
dotnet tool restore   # once per clone: installs CSharpier and run-script
dotnet r format       # format the code with CSharpier
dotnet r lint         # check style and analyzers, then build with warnings as errors
```

Before finishing a task, run `dotnet r format` and then `dotnet r lint`. Both must succeed.
