# Deployment Summary

- **Cloud / region:** AWS, us-east-1
- **Live URL:** https://kn9bckdpvg.us-east-1.awsapprunner.com
- **Health check:** https://kn9bckdpvg.us-east-1.awsapprunner.com/health returned HTTP 200 (checked 2026-12-09T12:23:43Z)
- **Pipeline:** aidlc-release-f229f, run 48300429125, succeeded

## What was deployed
The Docker image (.NET 8 API serving the React build) was built from `code/`, pushed to the project's ECR repository, and App Runner was updated to it. Database and JWT secrets come from Secrets Manager. Migrations are applied on startup, and the health check path is `/health`.

## Notes
- The demo seed runs in Development only, so the deployed database has no users yet. Users must be created before anyone can sign in.
- The URL replaces the earlier placeholder URL (`https://kn9bckdpvg.us-east-1.awsapprunner.com` served the placeholder image before this deployment).
- Resources are grouped in the AWS Resource Group `aidlc-expense-tracker-f229f`.
