# Deployment Runbook — Expense Tracker (v1)

Cloud: AWS, us-east-1. Provisioned by the release pipeline (GitHub Actions, workflow `aidlc-release-f229f`).

## Re-provision
Run the release workflow (workflow_dispatch) on branch `aidlc/expense_tracker`. Terraform state is in S3; reruns are idempotent.

## Key resources
- App Runner service: `expense-api-f229f` (placeholder image until Deployment)
- ECR repo: `expense-api-f229f`
- RDS PostgreSQL: `expense-db-f229f` (single-AZ, private, 7-day backups)
- Secrets Manager: `expense-db-connection-f229f`, `expense-jwt-key-f229f`
- Placeholder URL: https://pzpe42cip7.us-east-1.awsapprunner.com

## Notes
- The App Runner service ignores later changes to its source configuration; the Deployment stage switches it to the private ECR image.
- No alerts are configured; check CloudWatch logs and `/health`.
- Teardown: `terraform destroy` against the same state. Secrets and ECR are force-deleted; the RDS has no final snapshot.
