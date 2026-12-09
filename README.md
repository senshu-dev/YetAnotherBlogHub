# BlogHub

A small full-stack publishing app that is intentionally a bit more than a CRUD demo. It has a separate OpenID Connect identity service, CQRS handlers, Redis output caching, RabbitMQ user events, and an Angular SPA.

[![CI](https://img.shields.io/badge/CI-GitHub_Actions-2088FF)](.github/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-22-DD0031)](https://angular.dev/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## What is inside

- A public article feed with search, sorting and pagination.
- Registration and sign-in through a dedicated IdentityServer host.
- Authenticated article authoring, editing, comments and tags.
- A separate user read model in the API, kept in sync through RabbitMQ events.
- Redis-backed output caching for public read endpoints.
- OpenAPI document and Scalar API reference in development.
- Docker Compose setup for the whole stack.

## Interface

The screenshots below use sample content to show the layout.

![Article feed](docs/screenshots/home.png)

![Identity sign-in](docs/screenshots/identity-login.png)

## Architecture

```mermaid
flowchart LR
    SPA[Angular SPA] -->|OIDC code + PKCE| ID[BlogHub.Identity]
    SPA -->|Bearer JWT| API[BlogHub.Api]
    API --> APP[BlogHub.Application]
    APP --> DOM[BlogHub.Domain]
    API --> INF[BlogHub.Infrastructure]
    INF --> PG[(PostgreSQL)]
    INF --> REDIS[(Redis)]
    ID --> IDB[(PostgreSQL identity)]
    ID -->|user.created / user.deleted| MQ[(RabbitMQ)]
    MQ --> INF
```

The backend follows a light clean architecture:

| Layer | Responsibility |
| --- | --- |
| `BlogHub.Domain` | Entities and integration event contracts. No framework dependencies. |
| `BlogHub.Application` | CQRS commands, queries, validation, DTOs and repository interfaces. |
| `BlogHub.Infrastructure` | EF Core persistence, repositories, RabbitMQ consumer and Redis-facing services. |
| `BlogHub.Api` | HTTP endpoints, authentication, OpenAPI, caching policies and error handling. |
| `BlogHub.Identity` | ASP.NET Identity + Duende IdentityServer, login and registration UI. |

## Tech stack

| Area | Choice |
| --- | --- |
| Runtime | .NET 10 LTS, ASP.NET Core 10 |
| API style | Controllers, MediatR 12.5, FluentValidation 12 |
| Persistence | EF Core 10, PostgreSQL 17, Npgsql 10 |
| Cache | Redis 8, ASP.NET Core output caching |
| Messaging | RabbitMQ 4, RabbitMQ.Client 7 async API |
| Logging | Serilog |
| Identity | Duende IdentityServer 8, ASP.NET Identity |
| Frontend | Angular 22 standalone components, signals, zoneless change detection |
| Frontend auth | `oidc-client-ts` with authorization code + PKCE |
| API docs | Built-in OpenAPI + Scalar |
| Tests | xUnit v3, AwesomeAssertions, FakeItEasy, EF Core InMemory, Vitest |
| Tooling | Central package management, Docker Compose, GitHub Actions |

## Quick start with Docker

Requirements: Docker or Podman with Compose v2 support.

```bash
cp .env.example .env
docker compose up --build
```

When all services are healthy:

| Service | URL |
| --- | --- |
| Frontend | http://localhost:4200 |
| API | http://localhost:8080 |
| API reference | http://localhost:8080/scalar/v1 |
| Identity | http://localhost:8081 |
| RabbitMQ management | http://localhost:15672 |

Use the credentials from `.env` for RabbitMQ. The default development credentials are `bloghub` / `bloghub`.

The API and identity database migrations are applied automatically when `ASPNETCORE_ENVIRONMENT=Development`. If no migration files are present, the schema is created from the EF Core model. For a production-like run, apply migrations as a separate deployment step.

## Local development

Start only the infrastructure:

```bash
docker compose up postgres redis rabbitmq -d
```

Run the backend:

```bash
cd backend
dotnet restore BlogHub.slnx
dotnet run --project src/BlogHub.Identity
dotnet run --project src/BlogHub.Api
```

Run the frontend:

```bash
cd frontend
npm ci
npm start
```

The frontend expects the API at `http://localhost:8080/api` and the identity server at `http://localhost:8081`. Both are configured in `frontend/src/environments/environment.ts`.

## Configuration

Backend settings live in `appsettings.json` and can be overridden with environment variables.

| Key | Purpose |
| --- | --- |
| `ConnectionStrings__Postgres` | API or identity PostgreSQL connection string. |
| `ConnectionStrings__Redis` | Redis connection used by output caching. |
| `Jwt__Authority` | Identity discovery endpoint used by the API. |
| `Jwt__Audience` | Expected access token audience. |
| `Identity__IssuerUri` | Public issuer URL used in discovery and tokens. |
| `Cors__AllowedOrigins__0` | Frontend origin allowed by the API and identity server. |
| `RabbitMq__Host`, `RabbitMq__User`, `RabbitMq__Password` | Event broker connection. |
| `IdentityServer__LicenseKey` | Optional Duende license key. |

The SPA uses `src/environments/environment.ts` for development and `environment.production.ts` for production builds. The production build uses relative `/api` calls, which the bundled nginx configuration proxies to the API container. If you expose the identity server at a different public URL, update `identityUrl` in `environment.production.ts` and rebuild the frontend.

## API overview

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `GET` | `/api/articles` | No | Paged article feed with `search`, `sortBy`, `sortDirection`. |
| `GET` | `/api/article/{id}` | No | Article with author, tags and comments. |
| `GET` | `/api/article/{id}/comments` | No | Comments for an article. |
| `GET` | `/api/tags` | No | All tags. |
| `GET` | `/api/my-articles` | Yes | Current user's articles. |
| `POST` | `/api/article/create` | Yes | Create an article. |
| `PUT` | `/api/article/{id}/update` | Yes | Update an owned article. |
| `DELETE` | `/api/article/{id}/delete` | Yes | Delete an owned article. |
| `POST` | `/api/article/{id}/comments` | Yes | Add a comment. |
| `DELETE` | `/api/article/{id}/comments/{commentId}` | Yes | Delete an owned comment. |
| `GET` | `/api/my-tags` | Yes | Current user's tags. |
| `POST` | `/api/tag/create` | Yes | Create a tag. |
| `DELETE` | `/api/tag/{id}/delete` | Yes | Delete an owned tag. |
| `POST` | `/api/article/{id}/tags` | Yes | Attach a tag. |
| `DELETE` | `/api/article/{id}/tags/{tagId}` | Yes | Detach a tag. |
| `GET` | `/health` | No | Database health check. |

Validation failures return RFC 7807 `ValidationProblemDetails`. Missing resources return `404`, duplicate tags return `409`.

## Tests

```bash
dotnet build backend/BlogHub.slnx
dotnet test backend/BlogHub.slnx --no-build
cd frontend && npm test -- --watch=false
```

The backend tests cover handlers, validation, repository queries and controller wiring. The frontend test setup uses Vitest through the Angular unit-test builder.

## Common commands

```bash
make up        # build and start the whole stack
make down      # stop the stack
make logs      # follow container logs
make test      # backend and frontend tests
make migrate   # apply EF Core migrations manually
```

## Documentation

- [Architecture](docs/architecture.md)
- [API reference](docs/api.md)

## Project layout

```text
backend/
  src/
    BlogHub.Domain/
    BlogHub.Application/
    BlogHub.Infrastructure/
    BlogHub.Api/
    BlogHub.Identity/
  tests/BlogHub.Tests/
  Dockerfile.api
  Dockerfile.identity
frontend/
  src/app/
    core/          API client, auth service, interceptors, guard
    pages/         Home, article, create article, auth callbacks
    shared/        Navbar, article card, pagination
  Dockerfile
compose.yaml
docs/
```

## Notes on the modernization

This repository started as a .NET 7 / IdentityServer4 / Angular 17 learning project. The current version keeps the original shape and updates the parts that aged badly:

- .NET 7 and IdentityServer4 are replaced by .NET 10 LTS and Duende IdentityServer 8.
- AutoMapper is gone. Mapping is explicit and easy to trace.
- MediatR is pinned to 12.5.0, the last Apache-2.0 release before the licensing change.
- The reflection-based search and sort pipeline was replaced with database queries and a whitelist of sort fields.
- Repository-level cache invalidation was replaced by HTTP output caching with tag-based eviction.
- The RabbitMQ consumer uses the async client, durable queues, manual acknowledgements and idempotent user commands.
- The Angular app is a zoneless, standalone, signal-based SPA with PKCE and no client secret.
- Dependencies are kept inside the repository: NuGet packages go to `backend/.nuget`, npm packages to `frontend/node_modules`, npm cache to `frontend/.npm-cache`. A local .NET SDK can live in `backend/.dotnet`; all of these paths are ignored by git and can be removed safely.

Duende IdentityServer is free for development and for small organizations under its Community Edition terms. Check the Duende license before using the identity host in a commercial deployment.

## License

MIT. See [LICENSE](LICENSE). Contributions are welcome; see [CONTRIBUTING.md](CONTRIBUTING.md).
