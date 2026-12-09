output "app_url" {
  description = "Address users open."
  value       = "https://${aws_apprunner_service.api.service_url}"
}

output "health_check_url" {
  description = "Health endpoint of the deployed application."
  value       = "https://${aws_apprunner_service.api.service_url}/health"
}

output "apprunner_service_arn" {
  value = aws_apprunner_service.api.arn
}

output "apprunner_service_name" {
  value = aws_apprunner_service.api.service_name
}

output "ecr_repository_url" {
  value = aws_ecr_repository.api.repository_url
}

output "ecr_repository_name" {
  value = aws_ecr_repository.api.name
}

output "apprunner_access_role_arn" {
  value = aws_iam_role.access.arn
}

output "apprunner_instance_role_arn" {
  value = aws_iam_role.instance.arn
}

output "db_connection_secret_arn" {
  value = aws_secretsmanager_secret.db_connection.arn
}

output "jwt_key_secret_arn" {
  value = aws_secretsmanager_secret.jwt_key.arn
}

output "db_host" {
  value = aws_db_instance.main.address
}

output "resource_group_name" {
  value = aws_resourcegroups_group.project.name
}
