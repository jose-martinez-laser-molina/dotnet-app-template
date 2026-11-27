---
name: localized-texts
description: "Trigger: user-visible text, message, label, error message, translation, resx, Strings. Add and use localized texts from Strings.resx."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load before writing any text the user can see: pages, messages, prompts, validation or error messages.

## Hard Rules

- Never write a user-visible text as a literal in code. Use the generated `Strings` class, such as `Strings.SettingsErrorMessage`.
- `Source/Resources/Strings.resx` holds Spanish, the default language used for any language without a translation. Each other language has `Strings.<culture>.resx`, such as `Strings.en.resx`.
- Add, rename or remove a text in every `.resx` file at once.
- Name texts after where they appear and what they are: `SettingsErrorMessage`, `CustomerDeleteConfirmationMessage`.
- Write each language correctly, with its accents and punctuation (`ñ`, opening `¿` and `¡` in Spanish).
- Texts belong to adapters and the composition root, never to Domain or Application.
- Texts only for developers (logs, exception messages that never reach the user) stay in English in the code.

## Execution Steps

1. Add the entry to `Strings.resx` and to every `Strings.<culture>.resx`.
2. Build: `Strings` is generated in `obj/`; no `Strings.Designer.cs` is kept.
3. To add a language, create its `.resx` and add the culture to `SatelliteResourceLanguages` in `Source/MyApp.csproj`.

## Output Contract

List the text keys added, renamed or removed and the `.resx` files changed.
