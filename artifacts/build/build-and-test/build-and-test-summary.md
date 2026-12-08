# Build and Test Summary

Nothing was compiled or executed in the Build phase. Execution happens in Verify.

## Build
- **Tools**: .NET 8 SDK, Node 20+, npm
- **Units**: one (`expense-tracker`: API, SPA and PostgreSQL schema)
- **Status**: not yet built. The compile gate is `dotnet build -c Release`, `tsc --noEmit` and `npm run build`.

## Tests
| Suite | Command | Status |
|---|---|---|
| Backend unit (xUnit) | `dotnet test code/backend/ExpenseTracker.Api.Tests` | Not run |
| Frontend unit (Vitest) | `cd code/frontend && npm test -- --run` | Not run |
| Integration / smoke | See integration-test-instructions.md | Not run |
| Performance | See performance-test-instructions.md (sanity only) | Not run |

## Items for Verify to confirm
- The hand-written EF migration and snapshot match the model, or regenerate them with `dotnet ef`.
- Login, plus one read and one write per entity (Team, User, Expense), succeed against a real PostgreSQL.
- Every frontend API path exists on the backend at the same literal path.
- The Vite proxy port (5173 to 5080) connects.

## Next Steps
Proceed to VERIFY to run the pipeline.
