#!/usr/bin/env bash
# Builds the Expense Tracker image from code/, pushes it to ECR and points App Runner at it.
set -euo pipefail

REGION="${AIDLC_REGION:?AIDLC_REGION is not set}"
ECR_URL="${TF_OUT_ECR_REPOSITORY_URL:?missing ecr_repository_url output}"
SERVICE_ARN="${TF_OUT_APPRUNNER_SERVICE_ARN:?missing apprunner_service_arn output}"
ACCESS_ROLE_ARN="${TF_OUT_APPRUNNER_ACCESS_ROLE_ARN:?missing apprunner_access_role_arn output}"
DB_SECRET_ARN="${TF_OUT_DB_CONNECTION_SECRET_ARN:?missing db_connection_secret_arn output}"
JWT_SECRET_ARN="${TF_OUT_JWT_KEY_SECRET_ARN:?missing jwt_key_secret_arn output}"
WORKSPACE="${AIDLC_WORKSPACE:-$(pwd)}"
SHA="$(git -C "$WORKSPACE" rev-parse --short=12 HEAD 2>/dev/null || date -u +%Y%m%d%H%M%S)"
REGISTRY="${ECR_URL%%/*}"

echo "[1/5] Copying code/ to a temporary build directory"
BUILD_DIR="$(mktemp -d)"
trap 'rm -rf "$BUILD_DIR"' EXIT
tar -C "$WORKSPACE/code" --exclude='node_modules' --exclude='bin' --exclude='obj' \
    --exclude='dist' --exclude='.git' -cf - . | tar -C "$BUILD_DIR" -xf -

echo "[2/5] Building the image (tag $SHA)"
docker build -t "$ECR_URL:$SHA" -t "$ECR_URL:latest" "$BUILD_DIR"

echo "[3/5] Pushing the image to ECR"
aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "$REGISTRY" >/dev/null
docker push "$ECR_URL:$SHA" >/dev/null
docker push "$ECR_URL:latest" >/dev/null

wait_idle() {
  local status
  for _ in $(seq 1 60); do
    status="$(aws apprunner describe-service --service-arn "$SERVICE_ARN" --region "$REGION" \
      --query 'Service.Status' --output text)"
    case "$status" in
      RUNNING) return 0 ;;
      CREATE_FAILED|DELETE_FAILED|DELETED|PAUSED) echo "App Runner service is $status"; return 1 ;;
    esac
    echo "  service status: $status - waiting 10s"
    sleep 10
  done
  echo "Timed out waiting for the App Runner service"; return 1
}

echo "[4/5] Waiting for App Runner to be ready for an update"
wait_idle

echo "[5/5] Pointing App Runner at the new image"
SOURCE="$(jq -n \
  --arg image "$ECR_URL:$SHA" \
  --arg role "$ACCESS_ROLE_ARN" \
  --arg db "$DB_SECRET_ARN" \
  --arg jwt "$JWT_SECRET_ARN" \
  '{
    AuthenticationConfiguration: { AccessRoleArn: $role },
    AutoDeploymentsEnabled: false,
    ImageRepository: {
      ImageIdentifier: $image,
      ImageRepositoryType: "ECR",
      ImageConfiguration: {
        Port: "8080",
        RuntimeEnvironmentVariables: {
          ASPNETCORE_ENVIRONMENT: "Production",
          Database__MigrateOnStartup: "true"
        },
        RuntimeEnvironmentSecrets: {
          ConnectionStrings__Default: $db,
          Jwt__Key: $jwt
        }
      }
    }
  }')"

aws apprunner update-service \
  --service-arn "$SERVICE_ARN" \
  --region "$REGION" \
  --source-configuration "$SOURCE" \
  --health-check-configuration 'Protocol=HTTP,Path=/health,Interval=10,Timeout=5,HealthyThreshold=1,UnhealthyThreshold=5' \
  --query 'OperationId' --output text >/dev/null

# Give App Runner a moment to start the operation, then wait for it to finish.
sleep 15
wait_idle || { echo "Deployment did not reach RUNNING; check the App Runner application logs."; exit 1; }
echo "Deployed $ECR_URL:$SHA"
