# Contributing

Thanks for taking a look at BlogHub.

## Before opening a pull request

1. Create a branch from `main`.
2. Keep the change focused. Small pull requests are easier to review.
3. Add or update tests when behavior changes.
4. Run the checks locally:

```bash
dotnet build backend/BlogHub.slnx
dotnet test backend/BlogHub.slnx --no-build
npm --prefix frontend test -- --watch=false
npm --prefix frontend run build
```

## Code style

- The backend uses nullable reference types and file-scoped namespaces.
- The frontend uses standalone Angular components, signals and the new control flow syntax.
- Keep user-facing error messages short and specific.
- Do not add a dependency unless it replaces something that is harder to maintain in this repository.

## Commit messages

Use a short imperative subject, for example:

```text
Add tag ownership checks
Fix output cache invalidation on article delete
```
