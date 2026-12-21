# Agent guidelines

A .NET 10 console application with hexagonal architecture. These rules apply to every task; the skills below hold the rules of specific areas.

## Skills

Before a task that touches an area below, read its `SKILL.md`.

| Skill | Load when |
| --- | --- |
| [hexagonal-architecture](.agents/skills/hexagonal-architecture/SKILL.md) | Adding or moving code: features, entities, use cases, ports, adapters, folders, applications |
| [localized-texts](.agents/skills/localized-texts/SKILL.md) | Writing any text the user can see |
| [testing](.agents/skills/testing/SKILL.md) | Adding a feature, fixing a bug, adding a port or writing tests |
| [settings-and-secrets](.agents/skills/settings-and-secrets/SKILL.md) | Adding a setting or touching `appsettings*.json`, company files or publishing |
| [decisions](.agents/skills/decisions/SKILL.md) | Starting any task, or when the user states a decision about technologies, presentation or behavior |
| [git-commit](.agents/skills/git-commit/SKILL.md) | Creating a commit or writing a commit message |
| [git-compact](.agents/skills/git-compact/SKILL.md) | Compacting, squashing or joining local commits |

When a task adds or changes a technology, library, tool, setting or command, update the skill that covers it, or create a new skill in `.agents/skills/` and add it to this table. A change that no skill describes is not finished.

## Before implementing a task

- When the user asks for a new feature unrelated to the uncommitted changes in the worktree, first ask whether to commit those changes.
- Read the decisions index in `docs/decisions/README.md` and apply the decisions of the areas the task touches.
- Ask the user every question you have about the task before implementing it.
- Then present what you understood and what you assumed, and wait for the user to confirm before writing code.

## Writing code

- Write all code in English: names of types, members, variables and parameters, and comments.
- Write correct, simple and readable code. When brevity and readability conflict, choose readability.
- Break long expressions, chains of calls and nested calls into intermediate variables or small functions with descriptive names.
- Do not declare a variable only to use it in the next line, unless that line would otherwise be too long.
- Comment only what is not obvious: why something is done, a workaround, or a non-intuitive constraint.

## Build, analyzers and dependencies

- Every warning is an error, and the build enforces the analyzers and the code style (`Directory.Build.props`, `.editorconfig`). Fix the cause of a warning; ask before silencing one or adding an exception to the rules.
- Ask before adding a dependency, such as a NuGet package or a tool, and before changing the build settings.

## Tools of the agent

- To change files, use the file editing and writing tools, never terminal commands such as stream editors, redirections or inline scripts. They keep the encoding, the accents and the line endings, and they fail instead of changing the wrong text.
- When the task is about the code, such as how something works or what a change affects, use the code index when there is one. Do not use it for questions that are not about the code.
- Before using a library, framework or tool in a way the project does not already use it, look up its current documentation with the documentation tool when there is one.
- Run independent steps at the same time, such as several searches or reads.
- Delegate to another agent only work that is large and independent, such as a search across many folders. Do not delegate what a few tool calls solve.

## Checks after a task

Choose the size, then run its checks. Every command run must succeed.

- After a task, size the task just finished.
- Before committing, size all the changes the commit will hold, which may span several tasks, never only the last task. Several small tasks may add up to a medium or large commit.

| Size | The task changed | After the task | Before committing |
| --- | --- | --- | --- |
| No code | Only Markdown, comments or settings files (`appsettings*.json`), nothing that compiles | Nothing | Nothing |
| Very small | One localized change in one file, with no change to public signatures, such as a condition or a text | `dotnet r format` | Related tests, when there are any |
| Medium | Several files of one feature, such as a new use case with its port, fake and tests | `dotnet r format` and related tests | `dotnet r lint` and related tests |
| Large | Several features or layers, the folder structure, dependencies, or `Directory.Build.props` or `.editorconfig` | `dotnet r format`, `dotnet r lint` and `dotnet r test` | Nothing more |

Related tests are those in the test folders that mirror the changed code, plus the architecture tests when folders changed:

```shell
dotnet test --filter-namespace "MyApp.Tests.<Folder>*"
```
