# Release Summary — Operations (v1)

The release pipeline run succeeded (run 48059994429). The first run had failed on App Runner because the placeholder image was public but an access role was attached; the role was removed from the service and the rerun completed.

## Created (from terraform-outputs.json)
- App Runner service `expense-api-f229f`, running a placeholder image at https://pzpe42cip7.us-east-1.awsapprunner.com (health URL `/health` is not served by the placeholder)
- ECR repository `869588908060.dkr.ecr.us-east-1.amazonaws.com/expense-api-f229f`
- RDS PostgreSQL `expense-db-f229f.cbqmuee3itpm.us-east-1.rds.amazonaws.com`
- Secrets Manager secrets: DB connection and JWT key
- IAM roles: App Runner access and instance
- VPC, two subnets, security groups, VPC connector

The plan file attached to the run shows only the one resource that was added in the rerun (the App Runner service). The other resources were created by the earlier run.

## Next
Deployment stage: build and push the image, then switch the service to it.
