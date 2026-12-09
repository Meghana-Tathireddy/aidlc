# Deployment Runbook - expense tracker (AWS us-east-1)

## Provisioning
- Pipeline: `aidlc-release-f229f` (GitHub Actions), run 48297345989 - succeeded.
- Re-run: push a change to `artifacts/release/.aidlc-run-release` on branch `aidlc/expense_tracker`, or use workflow dispatch.
- Terraform state: S3 bucket set by the pipeline variables; versioned.

## Resources (from resources.json)
All named `expense-tracker-f229f-<purpose>`; grouped in the Resource Group `aidlc-expense-tracker-f229f`.
- VPC, two public subnets, internet gateway, route table, app and db security groups
- RDS PostgreSQL `expense-tracker-f229f-db` (single-AZ)
- ECR repository `expense-tracker-f229f-app`
- Secrets Manager: `expense-tracker-f229f-db-connection-ddpbf`, `expense-tracker-f229f-jwt-key-ddpbf`
- IAM roles: `expense-tracker-f229f-ecr-access-role`, `expense-tracker-f229f-app-role`
- App Runner VPC connector `expense-tracker-f229f-conn` and service `expense-tracker-f229f-app`

## Endpoints
- App URL (placeholder image until Deployment): https://kn9bckdpvg.us-east-1.awsapprunner.com
- Health: https://kn9bckdpvg.us-east-1.awsapprunner.com/health

## Operations
- Find everything: AWS console > Resource Groups > `aidlc-expense-tracker-f229f`.
- Logs: CloudWatch log groups of the App Runner service.
- Teardown: `terraform destroy` against the same state; secrets have a recovery window.
- Cost: roughly USD 25-35 per month.
