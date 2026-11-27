---
name: settings-and-secrets
description: "Trigger: setting, configuration, appsettings, connection string, password, secret, company files, publish. Add settings without committing secrets."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load when an adapter needs a setting, or when touching `appsettings*.json`, company files or publishing.

## Hard Rules

- Never write passwords, connection data or any other secret in code or in a repository file, not even as a default value.
- Each installation has its own `appsettings.json` at the repository root, ignored by git. Company files, such as its logo, sit beside it and are ignored too.
- `appsettings.example.json` and the example company files hold sample values only.
- Publishing includes only the examples, so an update never overwrites an installation's settings or files.
- Each adapter that needs settings has its own settings type and receives it from outside. Only `Source/AppSettings.cs` reads the file; adapters never read files or environment variables to get settings.

## Execution Steps

1. Add the setting to its adapter's settings type, and that type to `AppSettings`.
2. Add it with a sample value to `appsettings.example.json`.
3. Add it to the local `appsettings.json` if there is one.
4. Pass the settings type to the adapter in `Program.cs`.

## Output Contract

List the settings added and confirm no real value was committed.
