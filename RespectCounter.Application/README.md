# RespectCounter.Application

Application use cases for authentication, people, activities, comments, reactions, and tags.

## What belongs here

Commands and queries, their MediatR handlers, validators, DTOs, and abstractions required by use cases belong here. EF Core implementations and HTTP controller concerns do not.

## Dependencies

References only `RespectCounter.Domain`. 
The API and Infrastructure projects reference Application; unit tests exercise its handlers and validators.

## Structure and conventions

Feature folders group `Commands`, `Queries`, and `Validators`. 

A request is dispatched through MediatR, while `ValidationBehavior<TRequest, TResponse>` runs registered FluentValidation validators before the handler.

Example: `AddPersonCommand` is handled by `AddPersonCommandHandler` and validated by `AddPersonCommandValidator`. 

Use `Shared/Contracts` for infrastructure-facing interfaces; do not reference Infrastructure from this project.

## Extending a use case

1. Add a request record and handler in the relevant feature folder.
2. Add a validator when input rules apply.
3. Add focused handler and validator tests in `tests/RespectCounter.Application.UnitTests`.
4. Dispatch the request from the API layer.

## Tests

See the [root README](../README.md) for setup and the application unit-test command.
