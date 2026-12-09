# Release Summary - Operations (version 1, rebuilt with current naming)

The release pipeline (run 48297345989) succeeded on AWS us-east-1. 17 tagged resources were created, per `resources.json`:

| Type | Name |
|---|---|
| VPC | expense-tracker-f229f-vpc |
| Subnets | expense-tracker-f229f-public-a, -public-b |
| Internet gateway / route table | expense-tracker-f229f-igw / -public-rt |
| Security groups | expense-tracker-f229f-app-sg, -db-sg |
| RDS PostgreSQL | expense-tracker-f229f-db (+ db-subnets group) |
| ECR | expense-tracker-f229f-app |
| Secrets | expense-tracker-f229f-db-connection-ddpbf, expense-tracker-f229f-jwt-key-ddpbf |
| IAM roles | expense-tracker-f229f-ecr-access-role, -app-role |
| App Runner | expense-tracker-f229f-app, VPC connector expense-tracker-f229f-conn |
| Resource Group | aidlc-expense-tracker-f229f |

Outputs: app URL https://kn9bckdpvg.us-east-1.awsapprunner.com (placeholder image; the real app is deployed in the Deployment stage), health URL `/health`.

No credentials or secrets are stored in the repository.
