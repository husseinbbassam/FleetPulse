# FleetPulse GKE Terraform Configuration

This Terraform configuration creates a Google Kubernetes Engine (GKE) Autopilot cluster for deploying FleetPulse.

## Prerequisites

1. Google Cloud SDK installed
2. Terraform installed (>= 1.0)
3. GCP project with billing enabled
4. Necessary APIs enabled:
   - Kubernetes Engine API
   - Compute Engine API

## Usage

1. Initialize Terraform:
```bash
terraform init
```

2. Create a `terraform.tfvars` file:
```hcl
project_id   = "your-gcp-project-id"
region       = "us-central1"
cluster_name = "fleetpulse-cluster"
```

3. Plan the deployment:
```bash
terraform plan
```

4. Apply the configuration:
```bash
terraform apply
```

5. Configure kubectl to use the cluster:
```bash
gcloud container clusters get-credentials fleetpulse-cluster --region us-central1
```

## Resources Created

- GKE Autopilot Cluster with:
  - Private nodes
  - Workload Identity enabled
  - Cloud Logging and Monitoring
  - Managed Prometheus

## Cleanup

To destroy all resources:
```bash
terraform destroy
```
