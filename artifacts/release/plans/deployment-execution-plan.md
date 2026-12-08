# Deployment Execution Plan

**Project**: Team Expense Tracker   **Cloud**: AWS   **Region**: us-east-1   **CI**: GitHub Actions

## Resources to create
| # | Resource | Type (Terraform) | Name | Size / tier | Hosts / purpose |
|---|---|---|---|---|---|
| 1 | VPC | aws_vpc | expense-vpc-<suffix> | 10.42.0.0/16 | private network for the app and database |
| 2 | Internet gateway, route table and association | aws_internet_gateway, aws_route_table, aws_route_table_association | expense-* | — | outbound internet |
| 3 | Two public subnets | aws_subnet | expense-subnet-a/b | two availability zones | RDS subnet group and App Runner connector |
| 4 | Security groups (2) | aws_security_group | expense-apprunner-sg, expense-db-sg | — | DB accepts 5432 only from the App Runner connector |
| 5 | DB subnet group | aws_db_subnet_group | expense-db-subnets | — | RDS placement |
| 6 | PostgreSQL database | aws_db_instance | expense-db-<suffix> | db.t3.micro, 20 GB gp3, single-AZ, not public | expense data |
| 7 | Generated DB password and JWT signing key | random_password | — | — | secrets |
| 8 | Secrets (2) | aws_secretsmanager_secret and version | expense-db-connection, expense-jwt-key | — | connection string and JWT key |
| 9 | Image registry | aws_ecr_repository | expense-api-<suffix> | — | API and SPA image |
| 10 | IAM roles and policies (2) | aws_iam_role | expense-apprunner-access, expense-apprunner-instance | — | ECR pull; read secrets |
| 11 | VPC connector | aws_apprunner_vpc_connector | expense-vpc-conn | — | App Runner to RDS |
| 12 | App Runner service | aws_apprunner_service | expense-api-<suffix> | 0.25 vCPU, 0.5 GB, 1 instance | API + SPA, health check `/health` |

## Design mapping
The design already targets AWS, so no mapping is needed. The App Runner service starts with a public placeholder image, because no application image exists yet. The Deployment stage builds and pushes the real image and switches the service to it.

## How it is created
1. The release pipeline runs on GitHub Actions. It installs Terraform, creates the S3 state bucket if missing, then runs `terraform init`, `plan` and `apply`.
2. The plan and the outputs are committed to `artifacts/release/results/`.

## Not in this step
- The application code is not deployed yet. This creates the infrastructure it will run on.
- No data seeding. The first team and manager are created later by data setup.

## Cost note
Roughly USD 25-35 per month: RDS db.t3.micro about 15, App Runner about 8-12, plus small amounts for storage, Secrets Manager and logs. These resources are billed to AWS account 869588908060 from creation.
