---
name: decisions
description: "Trigger: decision, decide, choose a technology, how to show data, what to do when, ADR, why was this done. Consult and record the project decisions in docs/decisions/."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load before starting any task, to find the decisions that apply to it, and whenever the user states a decision: a technology to use, how to present some data, what to do in some situation, or a change to an earlier decision.

## Hard Rules

- Decisions live in `docs/decisions/`, one file per decision, named `NNNN-short-title.md` with a four-digit number one higher than the last one (`0007-show-dates-in-local-time.md`).
- `docs/decisions/README.md` is the index: one row per decision, in number order. Read the index, never every decision; open only the decisions whose areas match the task.
- Write decisions in English, short: a reader should understand one in under a minute.
- Never change the decision of an accepted file. When a decision changes, record a new one and set the status of the old one, in its file and in the index, to `superseded by NNNN`. Fixing typos or adding links is allowed.
- Follow accepted decisions. When a task conflicts with one, tell the user before implementing and ask whether to supersede it.
- A decision that sets a rule an area must always follow also goes, as a short rule, into the skill of that area, with a link to the decision (`See docs/decisions/0007-....md`). The skill holds the rule; the decision holds why it was taken and its history.
- Record the decision in the same commit as the code that applies it, when there is code.

## Decision Gates

| The user says | Do |
| --- | --- |
| A decision with lasting effect: a technology, a format, a convention, a behavior in a situation | Propose recording it |
| An instruction that only affects the current task | Do not record it |
| Something that contradicts an accepted decision | Ask whether it supersedes that decision |

Areas are lowercase single words that name the part of the project the decision affects, such as `database`, `ui`, `domain`, `errors`, `settings`. Reuse the areas already in the index before inventing one.

## Execution Steps

To consult:

1. Read `docs/decisions/README.md`.
2. Open the accepted decisions whose areas match the task and apply them.

To record:

1. Draft the decision with the template below and show it to the user.
2. After the user confirms, write the file with status `accepted` and today's date.
3. Add its row at the end of the index table: `| [NNNN](NNNN-short-title.md) | <decision in one line> | <areas> | accepted |`.
4. When it supersedes another decision, update the status of the old one in its file and in the index.
5. When it sets a rule for an area, add the rule to that area's skill, or create a skill for it and add it to `AGENTS.md`.

Template:

```markdown
---
status: accepted
date: YYYY-MM-DD
areas: [area1, area2]
---

# NNNN. Short title

## Context

Why a decision was needed and the constraints at the time.

## Decision

What was decided, in one or two imperative sentences.

## Alternatives considered

- Option: why it was discarded.

## Consequences

What it implies: what is gained, what is lost, what must be done.
```

Leave out `Alternatives considered` when there were none.

## Output Contract

When consulting, name the decisions applied. When recording, report the file created and any decision superseded or skill updated.
