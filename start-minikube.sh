#!/bin/bash

echo "🚀 Setting up Grafana Observability Stack with Minikube..."
echo ""

# Check if minikube is installed
if ! command -v minikube &> /dev/null; then
    echo "❌ Minikube not found. Installing..."
    brew install minikube
fi

# Check if kubectl is installed
if ! command -v kubectl &> /dev/null; then
    echo "❌ kubectl not found. Installing..."
    brew install kubectl
fi

echo "✅ Prerequisites check complete"
echo ""

# Start minikube with enough resources
echo "🔧 Starting Minikube..."
minikube start --cpus=2 --memory=4096 --driver=docker

# Enable ingress addon
echo "🔧 Enabling Minikube addons..."
minikube addons enable ingress
minikube addons enable metrics-server

echo ""
echo "✅ Minikube is running!"
echo ""
echo "📦 Building Docker image in Minikube..."

# Set Docker environment to use Minikube's Docker daemon
eval $(minikube docker-env)

# Build the app image
cd "$(dirname "$0")"
docker build -t pyroscope-demo:latest -f Dockerfile .

echo ""
echo "🎯 Deploying observability stack to Kubernetes..."

# Apply all Kubernetes manifests
kubectl apply -f k8s/

echo ""
echo "⏳ Waiting for pods to be ready..."
sleep 10

# Wait for all pods to be running
kubectl wait --for=condition=ready pod --all --timeout=300s

echo ""
echo "✅ All pods are running!"
echo ""
echo "🌐 Setting up port forwarding..."

# Port forward services
kubectl port-forward svc/grafana 3000:3000 &
kubectl port-forward svc/tempo 3200:3200 4317:4317 &
kubectl port-forward svc/pyroscope 4040:4040 &
kubectl port-forward svc/pyroscope-demo 9000:8080 &

sleep 5

echo ""
echo "✅ Setup complete!"
echo ""
echo "📊 Access your services:"
echo "  🌐 Grafana:    http://localhost:3000 (admin/admin)"
echo "  🔍 Tempo:      http://localhost:3200"
echo "  🔥 Pyroscope:  http://localhost:4040"
echo "  🚀 Your App:   http://localhost:9000/weatherforecast"
echo ""
echo "🎯 Generate test traffic:"
echo "  for i in {1..20}; do curl http://localhost:9000/weatherforecast; sleep 1; done"
echo ""
echo "📝 View logs:"
echo "  kubectl logs -f deployment/pyroscope-demo"
echo ""
echo "🛑 To stop:"
echo "  kubectl delete -f k8s/"
echo "  minikube stop"
echo ""