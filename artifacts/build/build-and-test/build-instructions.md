# Build Instructions

## Prerequisites
- **Build tools**: .NET 8 SDK, Node.js 20+ with npm
- **Database**: PostgreSQL 14+ (for runtime and integration checks)
- **Environment variables** (API):
  - `ConnectionStrings__Default` — e.g. `Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=postgres`
  - `Jwt__Key` — at least 32 characters
  - `ASPNETCORE_ENVIRONMENT=Development` (applies migrations and seeds demo data)
- **System**: any OS, 2 GB RAM, 1 GB disk

## Build Steps

### 1. Install Dependencies
```bash
cd code/backend/ExpenseTracker.Api && dotnet restore
cd ../ExpenseTracker.Api.Tests && dotnet restore
cd ../../frontend && npm install
```

### 2. Configure Environment
```bash
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=postgres"
export Jwt__Key="dev-only-signing-key-at-least-32-characters-long"
```

### 3. Build All Units (clean compile gate — run before any runtime check)
```bash
cd code/backend/ExpenseTracker.Api && dotnet build -c Release --no-restore
cd ../ExpenseTracker.Api.Tests && dotnet build -c Release
cd ../../frontend && npx tsc --noEmit && npm run build
```

### 4. Verify Build Success
- **Expected**: 0 errors from `dotnet build` and `tsc`; Vite writes `code/frontend/dist/`.
- **Artifacts**: `bin/Release/net8.0/` for the API, `frontend/dist/` for the SPA.
- **Acceptable warnings**: nullable and NuGet vulnerability advisories that do not fail the build.
- **Migration check**: the migration and snapshot were hand-written. Run `dotnet ef migrations has-pending-model-changes` (or `dotnet ef migrations add Check` and confirm it is empty) to confirm they match the model. If not, regenerate the migration with `dotnet ef`.

### 5. Start the whole application together
```bash
# terminal 1
cd code/backend/ExpenseTracker.Api && dotnet run          # http://localhost:5080
# terminal 2
cd code/frontend && npm run dev                           # http://localhost:5173
```
The Vite dev server proxies `/api` to `http://localhost:5080`, which matches the API's default Development URL. Confirm connectivity with `curl http://localhost:5173/api/currencies` (expect 200 through the proxy) and `curl http://localhost:5080/health`.

## Troubleshooting

### Dependency errors
- **Cause**: no NuGet or npm registry access, or wrong SDK version.
- **Solution**: check `dotnet --version` is 8.x and Node is 20+, then retry restore/install.

### Compilation errors
- **Cause**: type mismatch between hand-written files.
- **Solution**: read the error file and line, fix it against the real definitions, and rebuild.

### API fails at startup with a database error
- **Cause**: PostgreSQL is not reachable or the connection string is wrong.
- **Solution**: start PostgreSQL, create the database, and fix `ConnectionStrings__Default`.
