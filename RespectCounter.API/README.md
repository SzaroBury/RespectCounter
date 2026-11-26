# RespectCounter.API

The ASP.NET Core entry point: it exposes HTTP endpoints and translates incoming requests into Application-layer requests.

## Responsibilities

- Keep controllers focused on HTTP concerns, authorization, and dispatching through MediatR.
- Put request-to-command mapping in `Requests/` and `Extensions/` or `Mappers/`.
- Keep business rules and persistence logic out of controllers.

## Dependencies

References `RespectCounter.Application` and `RespectCounter.Infrastructure`. 
The integration test project references the API to host it in-process.

## Structure and conventions

Controllers are grouped by feature. For example, `PersonController` maps a `ProposePersonRequest` to an application command and sends it through `ISender`. 

Add authorization attributes at the endpoint when required; admin moderation endpoints use role-based authorization.

`Program.cs` wires up services, applies database initialization, and enables Swagger in Development. 

The API applies EF Core migrations during startup when configured for a database.

## Adding an endpoint

1. Define or reuse an HTTP request model.
2. Map it to an Application request; keep HTTP-specific mapping here.
3. Add a controller action that dispatches the request and returns an HTTP result.
4. Add or extend API integration tests in `tests/RespectCounter.IntegrationTests`.

## Tests

See the [root README](../README.md) for setup and the integration-test command.
