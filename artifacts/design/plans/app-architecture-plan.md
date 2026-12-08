# Application Architecture Plan

Scope: Team Expense Tracker (single unit: .NET 8 Web API + React/Vite/TS + PostgreSQL), per specs.md.

## Steps
- [ ] Generate components.md
- [ ] Generate component-methods.md
- [ ] Generate services.md
- [ ] Generate component-dependency.md
- [ ] Generate app-architecture.md (consolidated)
- [ ] Validate completeness and consistency

## Questions

## Question 1
How should the backend be structured?

A) Single ASP.NET Core project with layered folders (Controllers, Services, Data, Models) (Recommended for this scale)

B) Multi-project Clean Architecture (Api, Application, Domain, Infrastructure)

C) Minimal APIs with feature-folder slices

D) Other (please describe after [Answer]: tag below)

[Answer]: A) Single ASP.NET Core project with layered folders (Controllers, Services, Data, Models) (Recommended for this scale)

## Question 2
Which data access approach should be used?

A) EF Core with Npgsql and migrations (Recommended)

B) Dapper with hand-written SQL

C) Other (please describe after [Answer]: tag below)

[Answer]: A) EF Core with Npgsql and migrations (Recommended)

## Question 3
How should the React frontend manage server state and routing?

A) React Router + TanStack Query + a small fetch/axios API client (Recommended)

B) React Router + Redux Toolkit (RTK Query)

C) React Router + plain hooks/context with fetch

D) Other (please describe after [Answer]: tag below)

[Answer]: A) React Router + TanStack Query + a small fetch/axios API client (Recommended)

## Question 4
How should seed data (teams, users, roles) be provided?

A) EF Core seed on startup in Development only, with demo users and a documented password (Recommended)

B) SQL seed script run manually

C) Other (please describe after [Answer]: tag below)

[Answer]: A) EF Core seed on startup in Development only, with demo users and a documented password (Recommended)
