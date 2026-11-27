---
name: git-commit
description: "Trigger: commit, commit message, git commit, conventional commits. Write commit messages that follow Conventional Commits, with no agent attribution."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load before creating a commit or writing a commit message, including those written by other skills such as `git-compact`.

## Hard Rules

- Follow the Conventional Commits 1.0.0 specification: `<type>[optional scope][!]: <description>`, an optional body after a blank line, and optional footers after another blank line.
- Never state or hint that an agent or AI made the commit: no `Co-Authored-By` of an agent, no `Generated with` lines, no mention of any assistant or tool.
- Write the message in English.
- Mark breaking changes with `!` after the type or scope and a `BREAKING CHANGE: <what breaks>` footer.

## Decision Gates

| The change | Type |
| --- | --- |
| Adds a feature | `feat` |
| Fixes a bug | `fix` |
| Only documentation | `docs` |
| Restructures code without changing behavior | `refactor` |
| Improves performance | `perf` |
| Only tests | `test` |
| Build, dependencies or tools | `build` |
| CI configuration | `ci` |
| Formatting with no code change | `style` |
| Reverts a commit | `revert` |
| Anything else | `chore` |

- Scope: the category or adapter the change touches, such as `feat(offers)`. Omit it when the change spans several.

## Execution Steps

1. Run the checks that `AGENTS.md` requires before committing, sized over all the changes the commit holds.
2. Run `git status` and `git diff --cached --stat`. If something already staged does not belong to this commit, ask the user before committing.
3. Stage only the files of the change.
4. Write the description in the imperative, lowercase, without a final period, at most 72 characters.
5. Write a body when the reason or the scope of the change is not obvious: what changed and why, wrapped at 72 characters.

## Output Contract

Report the commit hash and its first line.
