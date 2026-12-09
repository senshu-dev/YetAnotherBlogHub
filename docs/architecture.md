# Architecture

BlogHub is split into two deployable backend hosts and one static SPA.

```mermaid
flowchart TB
    subgraph Browser
        SPA[Angular 22 SPA]
    end

    subgraph Backend
        ID[BlogHub.Identity :8081]
        API[BlogHub.Api :8080]
        APP[BlogHub.Application]
        DOM[BlogHub.Domain]
        INF[BlogHub.Infrastructure]
    end

    subgraph Data
        PG[(PostgreSQL)]
        REDIS[(Redis)]
        MQ[(RabbitMQ)]
    end

    SPA -->|authorization code + PKCE| ID
    SPA -->|Bearer JWT| API
    API --> APP
    APP --> DOM
    API --> INF
    INF --> PG
    INF --> REDIS
    INF --> MQ
    ID --> PG
    ID --> MQ
```

## Request flow

A typical write request:

1. Angular calls the API with an access token.
2. The API validates the JWT against the identity discovery document.
3. The controller builds a MediatR command and sends it through the pipeline.
4. `LoggingBehavior` records timing, then `ValidationBehavior` runs FluentValidation.
5. The handler loads and mutates domain entities through repository interfaces.
6. The infrastructure repository persists the change with EF Core.
7. A cache invalidation action filter evicts the `articles` and `tags` output cache tags when needed.
8. The response is returned as a DTO or `204 No Content`.

A typical read request:

1. The controller sends a query.
2. The handler loads a page of articles and then batches author and tag lookups to avoid N+1 queries.
3. The result is mapped into read DTOs.
4. Public GET endpoints may be served from Redis output cache.

## Identity and user synchronization

The identity host owns credentials and the login UI. The API owns the public user projection used for article authors and comments.

```mermaid
sequenceDiagram
    participant U as User
    participant SPA as Angular SPA
    participant ID as Identity
    participant MQ as RabbitMQ
    participant API as API

    U->>SPA: Open the app
    SPA->>ID: /connect/authorize (code + PKCE)
    ID->>U: Login or registration form
    U->>ID: Credentials
    ID-->>SPA: Authorization code
    SPA->>ID: /connect/token
    ID-->>SPA: Access token + refresh token

    U->>ID: Register
    ID->>MQ: user.created
    MQ->>API: CreateUserCommand
    API->>API: Upsert user projection

    SPA->>API: POST /api/article/create with Bearer token
    API->>API: Validate token and user id
```

The identity host publishes `user.created` and `user.deleted` to a durable direct exchange. The API consumer binds a durable queue to both routing keys. Both user commands are idempotent, so a redelivered message does not break the projection.

## Data model

```mermaid
erDiagram
    USERS ||--o{ ARTICLES : authors
    USERS ||--o{ TAGS : owns
    USERS ||--o{ COMMENTS : writes
    ARTICLES ||--o{ COMMENTS : has
    ARTICLES ||--o{ ARTICLE_TAGS : tagged
    TAGS ||--o{ ARTICLE_TAGS : used

    USERS {
        uuid id PK
        text name
    }
    ARTICLES {
        uuid id PK
        uuid user_id FK
        text title
        text details
        timestamptz created_at
        timestamptz updated_at
    }
    TAGS {
        uuid id PK
        uuid user_id FK
        text name
    }
    ARTICLE_TAGS {
        uuid id PK
        uuid article_id FK
        uuid tag_id FK
    }
    COMMENTS {
        uuid id PK
        uuid user_id FK
        uuid article_id FK
        text content
        timestamptz created_at
    }
```

## Caching

Only public read endpoints are cached:

- `GET /api/articles` with query-aware cache keys.
- `GET /api/article/{id}`.
- `GET /api/tags`.

Writes carry a `CacheInvalidation` attribute that evicts the relevant tags through `IOutputCacheStore`. This keeps cache ownership at the HTTP boundary and removes cache logic from repositories.

If `ConnectionStrings:Redis` is empty, ASP.NET Core falls back to the in-memory output cache. The Docker setup always provides Redis.

## Error handling

Exceptions are translated by `IExceptionHandler` implementations:

| Exception | Status |
| --- | --- |
| `ValidationException` | `400` with field errors |
| `NotFoundException` | `404` |
| `ConflictException` | `409` |
| Anything else | `500` with a generic problem detail |

## Testing strategy

- Handler tests use fake repositories, so business rules are tested without EF Core.
- Validation tests cover the request contracts.
- Repository tests use EF Core InMemory to exercise LINQ, search, sorting and grouping.
- Controller tests build a real service provider with MediatR, validation and InMemory persistence to verify the wiring.
- Frontend tests run through Vitest.
