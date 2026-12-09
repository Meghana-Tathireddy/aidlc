variable "region" {
  type        = string
  description = "Cloud region — set by the release pipeline from the project's configuration."
}

variable "name_suffix" {
  type        = string
  description = "This project's short id, part of every resource name — set by the release pipeline."
}

variable "db_instance_class" {
  type        = string
  default     = "db.t3.micro"
  description = "RDS instance class."
}

variable "db_allocated_storage" {
  type        = number
  default     = 20
  description = "RDS storage in GB."
}

variable "placeholder_image" {
  type        = string
  default     = "public.ecr.aws/aws-containers/hello-app-runner:latest"
  description = "Public image copied into the private registry so App Runner can start before the real image is deployed."
}
