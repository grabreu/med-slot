variable "env" {
  type = string
}

variable "workload" {
  type = string
}

variable "location" {
  type = string
}

variable "location_short" {
  type = string
}

variable "worker_cron" {
  type        = string
  description = "Cron expression, in UTC."
}
