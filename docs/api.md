# API reference

Base URL in development: `http://localhost:8080/api`

All authenticated endpoints expect `Authorization: Bearer <access_token>`.

## Articles

### List articles

```http
GET /api/articles?page=0&size=10&search=redis&sortBy=createdAt&sortDirection=desc
```

Response:

```json
{
  "items": [
    {
      "id": "0192...",
      "userId": "0192...",
      "title": "Caching public reads with Redis",
      "details": "A short note about output caching.",
      "createdAt": "2026-01-01T12:00:00+00:00",
      "updatedAt": null,
      "author": "alice",
      "tags": [{ "id": "0192...", "name": "dotnet" }]
    }
  ],
  "page": 0,
  "size": 10,
  "total": 1,
  "totalPages": 1
}
```

### Get an article

```http
GET /api/article/{id}
```

Returns the same shape plus a `comments` array.

### Get article comments

```http
GET /api/article/{id}/comments
```

Returns a list of comments with author names.

### Create an article

```http
POST /api/article/create
Content-Type: application/json

{
  "title": "A title with at least ten characters",
  "details": "Optional body"
}
```

Returns `201 Created` with the new article id.

### Update an article

```http
PUT /api/article/{id}/update
Content-Type: application/json

{
  "title": "Updated title",
  "details": "Updated body"
}
```

Returns `204 No Content`.

### Delete an article

```http
DELETE /api/article/{id}/delete
```

Returns `204 No Content`. Comments and tag links are removed by cascade.

## Comments

### Add a comment

```http
POST /api/article/{id}/comments
Content-Type: application/json

{ "content": "A useful comment" }
```

Returns `201 Created` with the new comment id.

### Delete a comment

```http
DELETE /api/article/{id}/comments/{commentId}
```

Returns `204 No Content`.

## Tags

### List all tags

```http
GET /api/tags
```

### List the current user's tags

```http
GET /api/my-tags
```

### Create a tag

```http
POST /api/tag/create
Content-Type: application/json

{ "name": "dotnet" }
```

Returns `201 Created`. A duplicate name for the same user returns `409 Conflict`.

### Delete a tag

```http
DELETE /api/tag/{id}/delete
```

Returns `204 No Content`.

### Attach a tag to an article

```http
POST /api/article/{id}/tags
Content-Type: application/json

{ "tagId": "0192..." }
```

### Detach a tag from an article

```http
DELETE /api/article/{id}/tags/{tagId}
```

## Health

```http
GET /health
```

Returns `Healthy` when the API can reach PostgreSQL.
