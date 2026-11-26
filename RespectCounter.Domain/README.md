# RespectCounter.Domain

The domain model for people, activities, comments, tags, users, reactions, and their relationships.

## What belongs here

Entities, domain behavior, contracts, and enums belong here. HTTP, database, and application orchestration concerns do not.

## Dependencies

This project has no project references. Application and Infrastructure depend on Domain; keep Domain independent of both.

## Structure and conventions

`Model/` contains entities and join entities; `Enums/` contains their statuses and reaction/activity types. Behavior that changes domain state should be expressed on the relevant entity—for example, `Person.Verify` updates its status and audit fields.

## Domain model and relationships

The model is centered around people, activities, comments, and tags. The relationships below describe the current domain model; persistence-specific behavior is configured in Infrastructure.

| Relationship | Cardinality | Notes |
| --- | --- | --- |
| `Person` — `Activity` | One-to-many | Each activity requires a person. |
| `Person` / `Activity` — `Comment` | One-to-many; optional on the comment side | `PersonId` and `ActivityId` are nullable. |
| `Comment` — `Comment` | Self-referencing; parent is optional | `ParentId` and `Children` represent comment replies. |
| `Person` / `Activity` — `Tag` | Many-to-many | Linked through `PersonTag` and `ActivityTag`, which also carry audit data. |
| `Person` / `Activity` / `Comment` — reactions | One-to-many | Each target has its own reaction entity; all derive from `BaseReaction`. |
| `User` — `Tag` | Many-to-many | Users have separate collections for favorite and recently browsed tags. |
| `User` — auditable entities | Referenced by audit fields | Entities inherit `CreatedBy` and `LastUpdatedBy` from `Auditable`; inverse collections are not exposed on `User`. |

Comments have optional `ActivityId`, `PersonId`, and `ParentId` references. The current model does not enforce that exactly one of these references must be set.

## How to extend

1. Add or update a domain entity or enum.
2. Put state transitions and their invariants on the entity where appropriate.
3. Update persistence configuration in Infrastructure when the model shape changes.
4. Add behavior tests in `tests/RespectCounter.Domain.UnitTests`.

## Tests

See the [root README](../README.md) for setup and the domain unit-test command.
