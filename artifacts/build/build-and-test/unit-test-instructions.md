# Unit Test Execution

## Run Unit Tests

### 1. Execute All Unit Tests
```bash
# Backend (xUnit, service-level tests)
dotnet test code/backend/ExpenseTracker.Api.Tests -c Release --logger "trx;LogFileName=results.trx" --collect:"XPlat Code Coverage"

# Frontend (Vitest, validation tests)
cd code/frontend && npm test -- --run --coverage
```

### 2. Review Test Results
- **Expected**: all tests pass, 0 failures, for both suites.
- **Coverage target**: at least 70% on backend services and frontend validation.
- **Reports**: `code/backend/ExpenseTracker.Api.Tests/TestResults/`, `code/frontend/coverage/`.
- **Note**: the compile gate in the build instructions must pass first. A green test run does not prove the project compiles.

### 3. Fix Failing Tests
1. Read the failing test output.
2. Identify the failing case and whether the test or the code is wrong.
3. Fix it and rerun until everything passes.
