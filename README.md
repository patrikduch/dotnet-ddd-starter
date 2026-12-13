# dotnet-ddd-starter

A modern .NET 10 starter project demonstrating
Domain-Driven Design (DDD) and Clean Architecture.

## Architecture

![Clean Architecture](images/architecture_overview.png)

The project follows the Dependency Rule:
dependencies always point toward the domain.


### Layers

- **Domain** — Entities, Value Objects, Aggregates,
  Domain Events, and business rules.
- **Application** — Use cases and application orchestration.
- **Infrastructure** — Persistence and external integrations.
- **API** — HTTP endpoints and dependency injection.

## Principles

- Domain-Driven Design (DDD)
- Clean Architecture
- Dependency Inversion
- Rich Domain Model
- Separation of Concerns
- Framework-independent Domain Layer



## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE.md) file for details.

Copyright (c) 2026 Patrik Duch s.r.o.