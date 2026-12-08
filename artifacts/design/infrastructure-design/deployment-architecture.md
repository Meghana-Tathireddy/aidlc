# Deployment Architecture — Team Expense Tracker

## Topology
```
+---------+  HTTPS   +---------------------------+  5432  +-----------------+
| Browser |--------->| App Runner service        |------->| RDS PostgreSQL  |
| (SPA)   |          | ASP.NET Core API + SPA    |  (VPC) | single-AZ       |
+---------+          | static files, /health     |        +-----------------+
                     +---------------------------+
                          |            |
                          v            v
                  Secrets Manager  CloudWatch Logs
```

## Request routing
- `/api/*` handled by the API controllers.
- `/health` is the platform health check.
- All other paths serve static files from wwwroot, falling back to `index.html` for client-side routes.

## Deployment steps
1. Build the container image (multi-stage: frontend build, API publish, runtime).
2. Push the image to ECR.
3. Apply database migrations to RDS.
4. Deploy the new image to App Runner. Secrets are resolved from Secrets Manager into environment variables.
5. Confirm `/health` is OK and the login flow works.

## Operational notes
- One instance, so a deploy or failure means brief downtime. This is acceptable for small teams.
- Recovery relies on RDS automated backups.
- Logs are read in CloudWatch Logs. No alarms are configured.
- The first manager and team are created by data setup, since there is no admin screen. The demo seed is disabled in Production.
