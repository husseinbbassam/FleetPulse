terraform {
  required_version = ">= 1.0"
  
  required_providers {
    google = {
      source  = "hashicorp/google"
      version = "~> 6.0"
    }
  }
}

provider "google" {
  project = var.project_id
  region  = var.region
}

# Standard GKE Cluster with auto-scaling node pool
resource "google_container_cluster" "fleetpulse_standard" {
  name     = var.cluster_name
  location = var.region
  
  # Remove default node pool immediately after cluster creation
  remove_default_node_pool = true
  initial_node_count       = 1
  
  # Network configuration
  network    = "default"
  subnetwork = "default"
  
  # Private cluster configuration
  private_cluster_config {
    enable_private_nodes    = true
    enable_private_endpoint = false
    master_ipv4_cidr_block  = "172.16.0.0/28"
  }
  
  # IP allocation policy
  ip_allocation_policy {
    cluster_ipv4_cidr_block  = "/17"
    services_ipv4_cidr_block = "/22"
  }
  
  # Enable workload identity
  workload_identity_config {
    workload_pool = "${var.project_id}.svc.id.goog"
  }
  
  # Logging and monitoring
  logging_config {
    enable_components = ["SYSTEM_COMPONENTS", "WORKLOADS"]
  }
  
  monitoring_config {
    enable_components = ["SYSTEM_COMPONENTS"]
    managed_prometheus {
      enabled = true
    }
  }
  
  # Maintenance window
  maintenance_policy {
    daily_maintenance_window {
      start_time = "03:00"
    }
  }
}

# Auto-scaling node pool
resource "google_container_node_pool" "fleetpulse_node_pool" {
  name       = "${var.cluster_name}-node-pool"
  location   = var.region
  cluster    = google_container_cluster.fleetpulse_standard.name
  
  # Auto-scaling configuration
  autoscaling {
    min_node_count = var.min_node_count
    max_node_count = var.max_node_count
  }
  
  # Node configuration
  node_config {
    machine_type = var.machine_type
    disk_size_gb = 100
    disk_type    = "pd-standard"
    
    # OAuth scopes
    oauth_scopes = [
      "https://www.googleapis.com/auth/cloud-platform",
      "https://www.googleapis.com/auth/devstorage.read_only",
      "https://www.googleapis.com/auth/logging.write",
      "https://www.googleapis.com/auth/monitoring",
    ]
    
    # Labels
    labels = {
      environment = var.environment
      application = "fleetpulse"
    }
    
    # Taints for specialized workloads (optional)
    # taint {
    #   key    = "workload-type"
    #   value  = "processing"
    #   effect = "NO_SCHEDULE"
    # }
    
    # Workload identity
    workload_metadata_config {
      mode = "GKE_METADATA"
    }
    
    # Metadata
    metadata = {
      disable-legacy-endpoints = "true"
    }
  }
  
  # Node management
  management {
    auto_repair  = true
    auto_upgrade = true
  }
  
  # Upgrade settings
  upgrade_settings {
    max_surge       = 1
    max_unavailable = 0
  }
}

# Output cluster information
output "cluster_name" {
  value       = google_container_cluster.fleetpulse_standard.name
  description = "GKE cluster name"
}

output "cluster_endpoint" {
  value       = google_container_cluster.fleetpulse_standard.endpoint
  description = "GKE cluster endpoint"
}

output "cluster_ca_certificate" {
  value       = google_container_cluster.fleetpulse_standard.master_auth[0].cluster_ca_certificate
  description = "GKE cluster CA certificate"
  sensitive   = true
}

output "node_pool_name" {
  value       = google_container_node_pool.fleetpulse_node_pool.name
  description = "Node pool name"
}

output "region" {
  value       = var.region
  description = "GCP region"
}

output "kubectl_connection_command" {
  value       = "gcloud container clusters get-credentials ${google_container_cluster.fleetpulse_standard.name} --region ${var.region} --project ${var.project_id}"
  description = "Command to configure kubectl"
}
