# Deployment Summary

- **Status:** Live and healthy
- **App URL:** https://frt5vucwm5.us-east-1.awsapprunner.com
- **Health check:** https://frt5vucwm5.us-east-1.awsapprunner.com/health answered HTTP 200 (checked 2026-12-08T12:48:37Z)
- **Cloud / region:** AWS us-east-1
- **Service:** App Runner `expense-app-f229f`, image from private ECR `expense-api-f229f`
- **Database:** RDS PostgreSQL `expense-db-f229f` (private); connection string and JWT key in Secrets Manager

## History
- Earlier runs failed because App Runner can't change a service from a public image to a private ECR image. The service was renamed to `expense-app-f229f`, so Terraform replaced it. The service URL changed from the placeholder URL. The database was untouched.

## Notes
- Migrations apply at startup. The demo seed runs in Development only, so users must be created in the database before anyone can sign in.
- No alerts are configured. Logs go to CloudWatch.
