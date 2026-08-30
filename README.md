# WorkFlow

A project and task management platform built with **Angular** and **ASP.NET Core**, following Clean Architecture principles.

> Built as a portfolio project to demonstrate full-stack development skills — from domain modeling and CQRS in .NET to reactive Angular frontends with Signals and Drag & Drop Kanban boards.

## ✨ Features

- **Authentication** — JWT-based login and registration
- **Projects** — Create, update, and archive projects
- **Kanban Board** — Drag & Drop work item management with 5 status columns
- **Work Items** — Create, assign, move and filter tasks with priority levels
- **Role-based access** — Viewer / Developer / ProjectManager / Admin
- **Comments** — Per work item discussion threads

## 🏗 Architecture

```
Angular Frontend
      │
   HTTP/REST
      │
 ASP.NET Core API
      │
   Application        ← Use cases, CQRS (MediatR), FluentValidation
      │
     Domain           ← Entities, rules, repository interfaces
      │
  Infrastructure      ← EF Core, PostgreSQL, JWT service
```

The key principle: **Domain knows nothing about Infrastructure.**
Repository interfaces live in Domain; concrete implementations live in Infrastructure.
Application depends on abstractions, not concrete classes.

See [docs/architecture.md](docs/architecture.md) for a full breakdown.

## 🛠 Tech Stack

### Frontend
| Technology | Purpose |
|---|---|
| Angular 22 | SPA framework — standalone components, lazy loading |
| TypeScript | Type safety |
| Angular Material | UI component library |
| Angular CDK | Drag & Drop for Kanban |
| Signals | Reactive state management |
| Reactive Forms | Form handling with validation |
| HTTP Interceptors | JWT injection on every request |
| Route Guards | Auth protection |

### Backend
| Technology | Purpose |
|---|---|
| ASP.NET Core 9 | Web API |
| C# | Language |
| Entity Framework Core 9 | ORM |
| PostgreSQL | Database |
| MediatR | CQRS dispatcher |
| FluentValidation | Input validation |
| BCrypt.Net | Password hashing |
| Serilog | Structured logging |
| Swashbuckle | Swagger / OpenAPI |

## 🚀 Running locally

### With Docker (recommended)

```bash
git clone https://github.com/your-username/workflow
cd workflow

cp .env.example .env
# Edit .env and set a strong JWT_SECRET

docker compose up --build
```

| Service  | URL |
|---|---|
| Frontend | http://localhost:4000 |
| API      | http://localhost:5000 |
| Swagger  | http://localhost:5000/swagger |

### Without Docker

**Backend:**
```bash
# Requires PostgreSQL running locally
cd WorkFlow-app
dotnet run --project src/WorkFlow.Api
```

**Frontend:**
```bash
cd WorkFlow-app/workflow-web
pnpm install
pnpm start
```

## 🧪 Testing

```bash
# Backend
dotnet test

# Frontend
cd workflow-web
pnpm test
```

## 📁 Project structure

```
WorkFlow-app/
├── src/
│   ├── WorkFlow.Domain/          # Entities, enums, domain rules, repo interfaces
│   ├── WorkFlow.Application/     # CQRS commands & queries, validators, behaviors
│   ├── WorkFlow.Infrastructure/  # EF Core, repositories, JWT service
│   └── WorkFlow.Api/             # Controllers, middleware, Program.cs
│
├── workflow-web/                 # Angular frontend
│   └── src/app/
│       ├── core/                 # Auth service, guards, interceptors, models
│       ├── shared/               # Reusable components, pipes, directives
│       └── features/             # auth | dashboard | projects | work-items
│
├── docs/
│   ├── architecture.md
│   └── adr/
│       └── 001-clean-architecture.md
│
├── Dockerfile.api
├── Dockerfile.frontend
├── docker-compose.yml
└── nginx.conf
```

## 📖 Architecture decisions

See [`/docs/adr`](docs/adr/) for Architecture Decision Records.

## 🎓 Learning objective

This project was built to deepen practical knowledge of **Angular and TypeScript** while leveraging professional experience with **C#, ASP.NET Core and software architecture**.

The focus was on writing Angular the way senior engineers write it — signals instead of observables for state, standalone components, feature-based folder structure, guards, interceptors, and reactive forms — not just "making it work".
