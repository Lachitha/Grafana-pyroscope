#!/bin/bash

echo "🚀 Starting Complete Observability Stack with Docker..."
echo ""

# Stop any existing containers
echo "📦 Stopping existing containers..."
docker-compose down 2>/dev/null
docker stop tempo pyroscope prometheus grafana 2>/dev/null
docker rm tempo pyroscope prometheus grafana 2>/dev/null

# Kill any local processes on the ports
echo "🔧 Cleaning up local processes..."
lsof -ti:3000,3200,4040,4317,5000,9090 | xargs kill -9 2>/dev/null

echo ""
echo "🏗️  Building and starting Docker containers..."
docker-compose up -d --build

echo ""
echo "⏳ Waiting for services to be ready..."
sleep 10

# Wait for each service
echo "  Checking Tempo..."
until curl -s http://localhost:3200/ready | grep -q "ready"; do
  echo "    Waiting for Tempo..."
  sleep 2
done
echo "  ✅ Tempo ready"

echo "  Checking Pyroscope..."
until curl -s http://localhost:4040/ready | grep -q "ready"; do
  echo "    Waiting for Pyroscope..."
  sleep 2
done
echo "  ✅ Pyroscope ready"

echo "  Checking Grafana..."
until curl -s http://localhost:3000/api/health | grep -q "ok"; do
  echo "    Waiting for Grafana..."
  sleep 2
done
echo "  ✅ Grafana ready"

echo "  Checking App..."
sleep 5
until curl -s http://localhost:5000/weatherforecast > /dev/null 2>&1; do
  echo "    Waiting for App..."
  sleep 2
done
echo "  ✅ App ready"

echo ""
echo "🎯 Generating test traffic..."
for i in {1..20}; do
  curl -s "http://localhost:5000/weatherforecast" > /dev/null
  echo "  ✓ Request $i"
  sleep 0.5
done

echo ""
echo "✅ Setup complete!"
echo ""
echo "📊 Access your observability stack:"
echo "  🌐 Grafana:    http://localhost:3000 (admin/admin)"
echo "  📈 Prometheus: http://localhost:9090"
echo "  🔍 Tempo:      http://localhost:3200"
echo "  🔥 Pyroscope:  http://localhost:4040"
echo "  🚀 Your App:   http://localhost:5000/weatherforecast"
echo ""
echo "🎯 To view traces with profiles:"
echo "  1. Open: http://localhost:3000/explore"
echo "  2. Select 'Tempo' as data source"
echo "  3. Search for service: PyroscopeDemo"
echo "  4. Click on a trace"
echo "  5. Click on a span"
echo "  6. Look for 'Profiles for this span' button"
echo "  7. Click it to see the CPU flame graph!"
echo ""
echo "📝 View logs: docker-compose logs -f app"
echo "🛑 To stop: docker-compose down"
echo ""