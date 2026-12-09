# Deployment Execution Plan

**Project**: expense tracker   **Cloud**: AWS   **Region**: us-east-1   **CI**: GitHub Actions

Names follow `expense-tracker-f229f-<purpose>`. `xxxxx` = 5 random letters, chosen when the resource is created.

## Resources to create
| # | Resource | Type (Terraform) | Name | Size / tier | Hosts / purpose |
|---|---|---|---|---|---|
| 1 | VPC | aws_vpc | expense-tracker-f229f-vpc | 10.42.0.0/16 | private network for the app and database |
| 2 | Internet gateway | aws_internet_gateway | expense-tracker-f229f-igw | — | outbound internet |
| 3 | Public route table and 2 associations | aws_route_table, aws_route_table_association | expense-tracker-f229f-public-rt | — | routes subnets to the internet gateway |
| 4 | Two public subnets | aws_subnet | expense-tracker-f229f-public-a, expense-tracker-f229f-public-b | two availability zones | database placement and App Runner connector |
| 5 | App Runner connector security group | aws_security_group | expense-tracker-f229f-app-sg | — | outbound traffic from the app |
| 6 | Database security group | aws_security_group | expense-tracker-f229f-db-sg | — | accepts 5432 only from the app security group |
| 7 | DB subnet group | aws_db_subnet_group | expense-tracker-f229f-db-subnets | — | RDS placement |
| 8 | PostgreSQL database | aws_db_instance | expense-tracker-f229f-db | db.t3.micro, 20 GB gp3, single-AZ, not public | expense data |
| 9 | Generated database password and JWT key | random_password | — | — | secrets |
| 10 | Database connection secret | aws_secretsmanager_secret and version | expense-tracker-f229f-db-connection-xxxxx | — | connection string |
| 11 | JWT signing key secret | aws_secretsmanager_secret and version | expense-tracker-f229f-jwt-key-xxxxx | — | token signing |
| 12 | Image registry | aws_ecr_repository | expense-tracker-f229f-app | — | application image |
| 13 | Placeholder image copy | terraform_data (runs on the pipeline runner) | — | — | first image so App Runner can start from private ECR |
| 14 | App Runner pull role | aws_iam_role and policy attachment | expense-tracker-f229f-ecr-access-role | — | lets App Runner pull from ECR |
| 15 | App Runner instance role | aws_iam_role and policy | expense-tracker-f229f-app-role | — | lets the app read its two secrets |
| 16 | VPC connector | aws_apprunner_vpc_connector | expense-tracker-f229f-conn | — | App Runner to database |
| 17 | App Runner service | aws_apprunner_service | expense-tracker-f229f-app | 0.25 vCPU, 0.5 GB, 1 instance | API and frontend, health check `/health` |
| 18 | AWS Resource Group | aws_resourcegroups_group | aidlc-expense-tracker-f229f | — | lists every resource of this project in one place |

Every resource that takes tags gets `Project = "expense tracker"`, `Purpose` (what it is for), `aidlc_project = f229f` and `managed_by = "aidlc"`, plus a `Name` tag where AWS uses one.

## Design mapping
The design already targets AWS, so no mapping is needed.

## How it is created
1. The release pipeline runs on GitHub Actions. It installs Terraform, creates the S3 state storage if missing, then runs `terraform init`, `plan` and `apply`.
2. The plan and the outputs are committed to `artifacts/release/results/`.

## Not in this step
- The application code is not deployed yet. The App Runner service starts on a placeholder image. The Deployment stage builds the real image, pushes it to the registry and switches the service to it.
- No data seeding.

## Cost note
Roughly USD 25-35 per month: the database about 15, App Runner about 8-12, plus small amounts for storage, Secrets Manager and logs. These resources are billed to AWS account 869588908060 from creation.
