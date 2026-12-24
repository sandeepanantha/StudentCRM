#!/bin/bash
set -euo pipefail

for cmd in docker kind kubectl; do
  if ! command -v "$cmd" >/dev/null 2>&1; then
    echo "Error: '$cmd' is not installed or not in PATH."
    echo "Install Docker Desktop, then kind (https://kind.sigs.k8s.io/docs/setup/), and kubectl."
    exit 1
  fi
done

echo "Checking Docker daemon..."
docker info >/dev/null || { echo "Error: Docker daemon is not running. Start Docker Desktop."; exit 1; }

if ! kind get clusters | grep -qx studentcrm; then
  echo "Creating kind cluster 'studentcrm'..."
  kind create cluster --name studentcrm
fi

echo "Building backend image..."
docker build -t studentcrm/backend:latest ./Backend -f ./Backend/Dockerfile
echo "Building frontend image..."
docker build -t studentcrm/frontend:latest ./FrontEnd -f ./FrontEnd/Dockerfile

echo "Loading images into kind cluster..."
kind load docker-image studentcrm/backend:latest --name studentcrm
kind load docker-image studentcrm/frontend:latest --name studentcrm

echo "Applying k8s manifests..."
for manifest in k8s/namespace.yaml k8s/backend.yaml k8s/frontend.yaml; do
  kubectl apply -f "$manifest"
done

echo "Waiting for deployments..."
kubectl rollout status deployment/backend -n studentcrm --timeout=180s
kubectl rollout status deployment/frontend -n studentcrm --timeout=180s
kubectl get pods -n studentcrm

echo "Deployment complete."
echo "Frontend: kubectl port-forward -n studentcrm svc/frontend 5173:5173"
echo "Backend:  kubectl port-forward -n studentcrm svc/backend 8090:8090"
