---
name: git-compact
description: "Trigger: compact commits, squash commits, clean history, join commits. Join consecutive unpushed commits of the same feature, keeping their order."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load when the user asks to compact, squash or join local commits.

## Hard Rules

- Only rewrite unpushed commits: the range `@{upstream}..HEAD`. Never touch a pushed commit.
- Join only consecutive commits of the same feature. Never reorder commits.
- Rewrite without asking for confirmation and without a backup branch.
- Use `git commit-tree`, never `git rebase -i`: interactive editors are not available.
- Write the message of each joined commit with the `git-commit` skill.

## Decision Gates

| Situation | Action |
| --- | --- |
| `git status --porcelain` shows changes | Stop and ask the user |
| `git rev-parse @{upstream}` fails (no upstream) | Stop and ask the user |
| The range holds a merge commit | Stop and ask the user |
| No two consecutive commits share a feature | Report that there is nothing to compact |

Two consecutive commits share a feature when they have the same type and scope, such as `feat(offers)`, or when they change the same feature folders.

## Execution Steps

Run in Git Bash.

1. Check the gates above. Save the current head: `old=$(git rev-parse HEAD)`.
2. List the range in order: `git log --reverse --format='%H %s' --name-only @{upstream}..HEAD`.
3. Split the list into groups of consecutive commits of the same feature.
4. Set `parent=$(git rev-parse @{upstream})`. For each group, in order, with `last` the last commit of the group:
   - Single commit whose parent is still `parent`: keep it, `parent=<its hash>`.
   - Otherwise create the commit with the tree, author and dates of `last`:

   ```shell
   parent=$(
     GIT_AUTHOR_NAME="$(git log -1 --format=%an $last)" \
     GIT_AUTHOR_EMAIL="$(git log -1 --format=%ae $last)" \
     GIT_AUTHOR_DATE="$(git log -1 --format=%aI $last)" \
     GIT_COMMITTER_DATE="$(git log -1 --format=%cI $last)" \
     git commit-tree "$last^{tree}" -p "$parent" -F <message-file>
   )
   ```

   The message file holds the original message for a single commit, or a new message written with `git-commit` for a joined group.
5. Move the branch: `git reset --soft "$parent"`.
6. Verify that `git diff "$old" HEAD` is empty. If it is not, run `git reset --soft "$old"` and report the failure.

## Output Contract

Report each group as its original short hashes and subjects, then the new hash and subject. Add the old head hash, recoverable with `git reset --soft <hash>` while it stays in `git reflog`.
