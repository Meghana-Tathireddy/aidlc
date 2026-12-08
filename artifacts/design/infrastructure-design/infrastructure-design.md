# Infrastructure Design — Team Expense Tracker

Source: approved infrastructure-design-plan.md answers and app-architecture.md.

## Decisions
| Area | Decision |
|---|---|
| Target | AWS managed services |
| Compute | One container (ASP.NET Core 8 API) on AWS App Runner (ECS Fargate is an equivalent alternative), single instance, no HA |
| Frontend | Vite build output copied into the API image and served by the API as static files (wwwroot) with SPA fallback to index.html. No CDN, no CORS, same origin |
| Database | Amazon RDS for PostgreSQL, single-AZ, small instance class (e.g. db.t4g.micro), automated backups left at the default retention, private subnet access only |
| Secrets/config | AWS Secrets Manager holds the DB connection string and JWT signing key; injected into the container as environment variables at start |
| Image registry | Amazon ECR |
| Monitoring | Structured console logging (to CloudWatch Logs via the platform's default capture) and a `/health` endpoint used as the platform health check. No alerts, metrics or tracing stack |
| Scaling/availability | Single instance of each component, no HA |
| Messaging | None needed |
| Shared infrastructure | None; single unit |

## Component mapping
| Logical component | Infrastructure |
|---|---|
| React SPA | Static files inside the API container image |
| ASP.NET Core API | App Runner service from ECR image |
| PostgreSQL | RDS PostgreSQL instance |
| JWT key, DB connection string | Secrets Manager |
| Logs | CloudWatch Logs |

## Build and delivery
- Multi-stage Dockerfile: Node stage builds the frontend, .NET SDK stage publishes the API, runtime stage contains the API plus the frontend build in wwwroot.
- EF Core migrations are applied on startup (or as a pre-deploy step). The demo seed runs in Development only, never in AWS.

## Security
- RDS is not publicly accessible; only the API service connects, through a VPC connector and security group on port 5432.
- HTTPS is terminated by App Runner.
- The service's IAM role may read only the two secrets it needs.

## Environment variables
- `ConnectionStrings__Default`: from Secrets Manager
- `Jwt__SigningKey`: from Secrets Manager
- `ASPNETCORE_ENVIRONMENT=Production`

## Local development
Docker Compose with PostgreSQL and the API for local runs, or the Vite dev server proxying `/api` to the API. Local config uses an .env file; this does not change the AWS target.
