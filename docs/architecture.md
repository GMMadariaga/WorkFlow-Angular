# Architecture

## Overview

WorkFlow follows **Clean Architecture** with a hexagonal influence. The core rule is:

> Inner layers do not know about outer layers.

```
┌─────────────────────────────────────┐
│           Angular Frontend          │
└──────────────────┬──────────────────┘
                   │ HTTP / REST
┌──────────────────▼──────────────────┐
│           ASP.NET Core API          │
│   (controllers, middleware, DI)     │
└──────────────────┬──────────────────┘
                   │
┌──────────────────▼──────────────────┐
│           Application               │
│   Commands, Queries, Validators     │
│   MediatR Pipeline Behaviors        │
└──────────────────┬──────────────────┘
                   │ depends on ↓
┌──────────────────▼──────────────────┐
│              Domain                 │
│   Entities, Value Objects, Rules    │
│   Repository Interfaces             │
└─────────────────────────────────────┘
                   ▲
                   │ implements
┌──────────────────┴──────────────────┐
│          Infrastructure             │
│   EF Core, PostgreSQL, JWT          │
└─────────────────────────────────────┘
```

## Layers

### Domain (`WorkFlow.Domain`)

The innermost layer. Contains:
- **Entities** — `User`, `Project`, `WorkItem`, `Comment`, `ProjectMember`
- **Enums** — `ProjectStatus`, `WorkItemStatus`, `Priority`, `UserRole`
- **Domain rules** — enforced inside entity methods (e.g. `WorkItem.MoveTo()`)
- **Repository interfaces** — `IProjectRepository`, `IWorkItemRepository`, `IUserRepository`
- **Unit of Work interface** — `IUnitOfWork`
- **Domain exceptions** — `DomainException` (maps to HTTP 422)

Has **no** references to EF Core, ASP.NET, or any external library.

### Application (`WorkFlow.Application`)

Orchestrates use cases using the CQRS pattern via MediatR:

```
Application/
├── Auth/
│   ├── Commands/Login/
│   └── Commands/Register/
├── Projects/
│   ├── Commands/{CreateProject, UpdateProject, ArchiveProject}
│   └── Queries/{GetProject, GetProjects}
└── WorkItems/
    ├── Commands/{CreateWorkItem, AssignWorkItem, MoveWorkItem}
    └── Queries/{GetWorkItem, SearchWorkItems}
```

Every command/query follows the same structure:
- **Command/Query** record — the input DTO
- **Handler** — executes the use case
- **Validator** (optional) — FluentValidation rules

**MediatR Pipeline Behaviors** run before every handler:
1. `LoggingBehavior` — logs request name and elapsed time
2. `ValidationBehavior` — runs FluentValidation and throws on failure

### Infrastructure (`WorkFlow.Infrastructure`)

Implements interfaces defined in Domain:

- `WorkFlowDbContext` — EF Core DbContext that also implements `IUnitOfWork`
- `ProjectRepository`, `WorkItemRepository`, `UserRepository`
- `JwtService` — generates and validates JWT tokens
- EF entity configurations (snake_case table names, constraints, relationships)

### API (`WorkFlow.Api`)

The composition root:
- `Program.cs` — registers all services, middleware, JWT, Swagger
- Controllers — thin wrappers that delegate to MediatR
- `ExceptionHandlingMiddleware` — maps domain/application exceptions to HTTP codes

| Exception | HTTP Status |
|---|---|
| `ValidationException` | 400 Bad Request |
| `DomainException` | 422 Unprocessable Entity |
| `UnauthorizedAccessException` | 401 Unauthorized |
| `KeyNotFoundException` | 404 Not Found |
| `InvalidOperationException` | 409 Conflict |

## Frontend Architecture

```
src/app/
├── core/           # Singleton services & infrastructure
│   ├── auth/       # AuthService (signals), JWT storage
│   ├── guards/     # authGuard, noAuthGuard
│   ├── interceptors/ # authInterceptor — attaches Bearer token
│   └── models/     # TypeScript interfaces (mirrors backend DTOs)
│
├── shared/         # Reusable UI components, pipes, directives
│
└── features/       # Feature modules (lazy loaded)
    ├── auth/       # Login, Register
    ├── dashboard/  # Overview, stats
    ├── projects/   # Project list, project detail
    └── work-items/ # Kanban board
```

### State Management

WorkFlow uses Angular **Signals** for reactive state instead of NgRx or BehaviorSubjects:

```typescript
// In a component
readonly items = signal<WorkItemSummary[]>([]);
readonly loading = signal(false);

// Computed values derived from signals
readonly doneItems = computed(() =>
  this.items().filter(i => i.status === 'Done')
);
```

This provides simpler, more readable code while still being reactive.

### Data flow

```
User action
    │
    ▼
Component (signal mutation)
    │
    ▼
Service (HTTP call)
    │
    ▼
authInterceptor (attaches JWT)
    │
    ▼
ASP.NET Core API
    │
    ▼
Response updates signal
    │
    ▼
Template re-renders automatically
```
