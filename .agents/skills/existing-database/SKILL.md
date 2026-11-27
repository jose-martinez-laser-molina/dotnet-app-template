---
name: existing-database
description: "Trigger: database, table, column, SQL, migration, schema change, update_db_structure.sql. Only add to a preexisting database structure."
license: Proprietary
metadata:
  author: "Láser Molina"
  version: "1.0"
---

## Activation Contract

Load when the project reads or changes the structure of a database that existed before it.

## Hard Rules

- Never modify or remove a preexisting object: tables, columns, data types, keys, constraints, indexes, views, procedures or triggers. No drops, column changes or renames on them.
- The project may add tables and columns, and may modify or remove only those it added.
- Every structure change goes in `update_db_structure.sql` at the repository root: the commands that turn the preexisting database into the structure the application needs.
- `update_db_structure.sql` holds only structure commands for objects the project adds: no commands on preexisting objects, no data, no passwords or other secrets.
- The application connects with a user that has only the permissions it needs, never an administrator.

## Execution Steps

1. Before adding a table or column, tell the developer its name, type and why it is needed.
2. Create `update_db_structure.sql` with the first change; append each new change at the end.
3. When modifying or removing a table or column the project added, change its commands so the script still produces the correct structure.

## Output Contract

Repeat in the final summary every table or column added, with its type and reason.
