---
name: decisions
description: "Trigger: decision, decide, choose a technology, how to show data, what to do when, ADR, why was this done, supersede, amend. Consult and record the project decisions in docs/decisions/."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "2.0"
---

## Activation Contract

Load before starting any task, to find the decisions that apply to it, and whenever the user states a decision: a technology to use, how to present some data, what to do in some situation, or a change to an earlier decision.

## Hard Rules

- Decisions live in `docs/decisions/data/`, one file per decision, named `NNNN-short-title.md` with a four-digit number one higher than the highest number in `docs/decisions/data/` (`0007-show-dates-in-local-time.md`). Never take the number from the index: superseded decisions are not in it.
- `docs/decisions/README.md` is the index: one row per decision in force, fully or partially, in number order. Read the index, never every decision; open only the decisions whose areas match the task.
- One decision, one choice: do not join independent choices in one file, so that a later change supersedes a whole decision instead of a part of it.
- Write decisions in English, short: a reader should understand one in under a minute.
- Never change the decision of a recorded file. When a decision changes, record a new one and link both as described in Relations. Fixing typos, adding links and updating the relation fields and status are allowed.
- Follow the decisions in force. When a task conflicts with one, tell the user before implementing and ask whether to supersede or amend it.
- A decision that sets a rule an area must always follow also goes, as a short rule, into the skill of that area, with a link to the decision (`See docs/decisions/data/0007-....md`). The skill holds the rule; the decision holds why it was taken and its history.
- Record the decision in the same commit as the code that applies it, when there is code.

## Relations

A decision has one of three statuses:

| Status | Meaning | In the index |
| --- | --- | --- |
| `in force` | All of it applies | Yes |
| `partially superseded` | One or more later decisions replace part of it; the rest applies | Yes, with its summary rewritten to the part still in force and `amended by NNNN` |
| `superseded` | Later decisions replace all of it | No |

Decisions link to each other in both directions, like a doubly linked list. Each relation is a list in the front matter, because a decision may replace several and be replaced by several:

| The new decision | Field in the new one | Field in the old one | Old status |
| --- | --- | --- | --- |
| Replaces all of an old one | `supersedes: [NNNN]` | `superseded-by: [NNNN]` | `superseded` |
| Replaces part of an old one | `amends: [NNNN]` | `amended-by: [NNNN]` | `partially superseded` |

Both files also link each other in the body: the new one in its Context, the old one in a line under its title (`> Superseded by [0009](0009-....md).` or `> Partially superseded by [0007](0007-....md).`).

An amendment states exactly which part of the old decision it replaces and that the rest stays in force. When a decision would receive a second amendment, consolidate instead: record one decision that restates everything still in force on the topic and supersedes the original and all its amendments. A reader never needs more than two files to understand a topic.

## Decision Gates

| The user says | Do |
| --- | --- |
| A decision with lasting effect: a technology, a format, a convention, a behavior in a situation | Propose recording it |
| An instruction that only affects the current task | Do not record it |
| Something that contradicts a decision in force | Ask whether it supersedes or amends that decision |
| A change to part of a decision that already has an amendment | Propose consolidating |

Areas are lowercase single words that name the part of the project the decision affects, such as `database`, `ui`, `domain`, `errors`, `settings`. Reuse the areas already in the index before inventing one.

## Execution Steps

To consult:

1. Read `docs/decisions/README.md`.
2. Open the decisions whose areas match the task and apply them. For a `partially superseded` decision, open its amendments too.

To record:

1. Draft the decision with the template below and show it to the user.
2. After the user confirms, write the file in `docs/decisions/data/` with status `in force`, today's date and its relations.
3. Add its row at the end of the index table: `| [NNNN](data/NNNN-short-title.md) | <decision in one line> | <areas> |`.
4. For each decision it supersedes: set its status to `superseded`, add the new number to its `superseded-by`, add the link line under its title, and remove its row from the index.
5. For each decision it amends: set its status to `partially superseded`, add the new number to its `amended-by`, add the link line under its title, and rewrite its index row to the part still in force followed by `amended by NNNN`.
6. Point the skills that link a superseded or amended decision to the new one, and update their rules.
7. When it sets a rule for an area, add the rule to that area's skill, or create a skill for it and add it to `AGENTS.md`.

Template:

```markdown
---
status: in force
supersedes: []
superseded-by: []
amends: []
amended-by: []
date: YYYY-MM-DD
areas: [area1, area2]
---

# NNNN. Short title

## Context

Why a decision was needed and the constraints at the time. When it supersedes or amends others, link them here and, for an amendment, name the part it replaces.

## Decision

What was decided, in one or two imperative sentences.

## Alternatives considered

- Option: why it was discarded.

## Consequences

What it implies: what is gained, what is lost, what must be done.
```

Leave out `Alternatives considered` when there were none.

## Output Contract

When consulting, name the decisions applied. When recording, report the file created, the decisions superseded or amended, and the skills updated.
