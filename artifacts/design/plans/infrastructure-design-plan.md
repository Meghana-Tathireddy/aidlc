# Infrastructure Design Plan

Unit: expense-tracker (single unit: .NET 8 API + React/Vite SPA + PostgreSQL)

## Steps
- [ ] Analyze functional design and architecture
- [ ] Collect answers to the questions below
- [ ] Generate infrastructure-design.md
- [ ] Generate deployment-architecture.md

## Questions

## Question 1
Which deployment environment should the design target?

A) Local development only (Docker Compose with API, frontend, PostgreSQL)

B) Docker Compose for local plus a single cloud VM deployment

C) AWS managed services (e.g. ECS/App Runner, RDS PostgreSQL, S3/CloudFront)

D) Azure managed services (e.g. App Service, Azure Database for PostgreSQL, Static Web Apps)

E) Other (please describe after [Answer]: tag below)

[Answer]: C) AWS managed services (e.g. ECS/App Runner, RDS PostgreSQL, S3/CloudFront)

## Question 2
How should the React frontend be served?

A) Static build served by nginx container, proxying /api to the API

B) Static build on a CDN/static hosting, calling the API on a separate origin (CORS)

C) Served by the ASP.NET Core API as static files

D) Other (please describe after [Answer]: tag below)

[Answer]: C) Served by the ASP.NET Core API as static files

## Question 3
How should PostgreSQL be provided?

A) Container in Docker Compose with a named volume

B) Managed cloud PostgreSQL instance

C) Existing external PostgreSQL (connection string supplied by environment)

D) Other (please describe after [Answer]: tag below)

[Answer]: B) Managed cloud PostgreSQL instance

## Question 4
How should configuration and secrets (DB connection string, JWT signing key) be supplied?

A) Environment variables / .env file

B) Cloud secret manager

C) Other (please describe after [Answer]: tag below)

[Answer]: B) Cloud secret manager

## Question 5
What level of monitoring and logging is needed?

A) Console structured logging plus a /health endpoint only

B) A, plus cloud-native log aggregation and basic alerts

C) Full observability stack (metrics, tracing, dashboards)

D) Other (please describe after [Answer]: tag below)

[Answer]: A) Console structured logging plus a /health endpoint only

## Question 6
Which scaling and availability expectations apply (small teams)?

A) Single instance of each component, no HA

B) Multiple API instances behind a load balancer, managed DB with backups

C) Other (please describe after [Answer]: tag below)

[Answer]: A) Single instance of each component, no HA
