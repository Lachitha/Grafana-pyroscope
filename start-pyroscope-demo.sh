#!/bin/bash

echo "🚀 Starting Grafana Pyroscope Demo Setup"
echo "======================================="

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker is not running. Please start Docker first."
    exit 1
fi

# Start Pyroscope server if not already running
if ! docker ps | grep -q pyroscope; then
    echo "🔥 Starting Pyroscope server..."
    docker run -d --name pyroscope -p 4040:4040 grafana/pyroscope
    echo "✅ Pyroscope server started on http://localhost:4040"
else
    echo "✅ Pyroscope server is already running on http://localhost:4040"
fi

# Wait for Pyroscope to be ready
echo "⏳ Waiting for Pyroscope to be ready..."
sleep 5

# Check if .NET app is running
if lsof -Pi :5000 -sTCP:LISTEN -t >/dev/null ; then
    echo "✅ .NET application is already running on http://localhost:5000"
else
    echo "🔧 Starting .NET application..."
    echo "📝 Run this command in another terminal:"
    echo "   cd '/Users/lachithayapa/Desktop/Grafana pyroscope/PyroscopeDemo' && dotnet run --urls='http://localhost:5000'"
fi

echo ""
echo "🎯 Test your application:"
echo "   curl http://localhost:5000/weatherforecast"
echo "   curl http://localhost:5000/cpu-intensive"
echo "   curl http://localhost:5000/memory-test"
echo ""
echo "📊 Access Pyroscope UI:"
echo "   http://localhost:4040"
echo ""
echo "💡 Generate some load to see profiling data:"
echo "   for i in {1..10}; do curl http://localhost:5000/cpu-intensive; done"
echo ""
echo "🔥 Happy profiling!"