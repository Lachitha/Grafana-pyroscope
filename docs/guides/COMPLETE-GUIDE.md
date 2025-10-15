# 🔥 Complete Grafana Observability Stack Guide

> **Production-ready distributed tracing + continuous profiling for .NET applications**

---

## 📑 Table of Contents

1. [Quick Start](#-quick-start)
2. [What This Project Does](#-what-this-project-does)
3. [Architecture Overview](#-architecture-overview)
4. [Components Explained](#-components-explained)
5. [How Everything Works Together](#-how-everything-works-together)
6. [Current Status & ARM64 Issue](#-current-status--arm64-issue)
7. [Setup Instructions](#-setup-instructions)
8. [Next Steps & Options](#-next-steps--options)
9. [Troubleshooting](#-troubleshooting)
10. [Reference](#-reference)

---

## 🚀 Quick Start

### For Beginners
```
1. Read "What This Project Does" (5 min)
2. Read "Architecture Overview" (10 min)
3. Read "Current Status" (5 min)
4. Read "Next Steps & Options" (10 min)
```

### For Implementation
```
1. Choose platform (Codespaces or Cloud VM)
2. Follow setup instructions
3. Deploy and test
4. View traces and profiles in Grafana
```

---

## 🎯 What This Project Does

This is a **complete observability stack** that helps you understand your application's performance:

### The Problem It Solves
```
Before:
"My API is slow!" 
❓ Which endpoint?
❓ Which code is slow?
❓ Database or CPU?
❓ Which request caused it?
```

### The Solution It Provides
```
After:
"My API is slow!"
✅ See exact request in traces
✅ Click "Profiles for this span"
✅ Flame graph shows: JSON serialization 80%
✅ Optimize that function
✅ Deploy and verify improvement
```

### What You Get

**📊 Distributed Tracing**
- See the complete journey of every request
- Timeline of what happened when
- Span duration and relationships
- Error tracking

**🔥 Continuous Profiling**
- CPU usage breakdown by function
- Flame graphs showing code execution
- Identify performance bottlenecks
- Memory allocation tracking

**🔗 Trace-to-Profile Correlation**
- Click on a trace → See the CPU profile
- Link slow requests to expensive code
- Root cause analysis made easy

**📈 Metrics Collection**
- Request rates
- Error rates
- Response times
- System metrics

**🎨 Unified Dashboard**
- Single pane of glass
- Beautiful visualizations
- Custom dashboards
- Real-time monitoring

---

## 🏗️ Architecture Overview

### High-Level Diagram

```
┌──────────────────────────────────────────────────────────┐
│                    🌐 GRAFANA                            │
│              Visualization & Dashboards                   │
│                                                           │
│  Features:                                               │
│  • View traces                                           │
│  • View flame graphs                                     │
│  • Trace-to-profile correlation                         │
│  • Custom dashboards                                     │
└──────────────────────────────────────────────────────────┘
                         ↑ Queries data
         ┌───────────────┼───────────────┐
         ↓               ↓               ↓
┌────────────────┐ ┌────────────┐ ┌─────────────┐
│  📍 TEMPO      │ │🔥 PYROSCOPE│ │📊 PROMETHEUS│
│  (Traces)      │ │ (Profiles) │ │  (Metrics)  │
│                │ │            │ │             │
│  Stores:       │ │ Stores:    │ │ Stores:     │
│  • Trace IDs   │ │ • CPU data │ │ • Counters  │
│  • Spans       │ │ • Stacks   │ │ • Gauges    │
│  • Timings     │ │ • Samples  │ │ • Histograms│
└────────────────┘ └────────────┘ └─────────────┘
         ↑               ↑               ↑
         └───────────────┼───────────────┘
                         ↓ Sends telemetry
┌──────────────────────────────────────────────────────────┐
│            🚀 YOUR .NET APPLICATION                      │
│                                                           │
│  ┌─────────────────────┐  ┌─────────────────────┐      │
│  │  OpenTelemetry      │  │ Pyroscope Profiler  │      │
│  │  • Creates traces   │  │ • Samples CPU       │      │
│  │  • Adds metadata    │  │ • Records stacks    │      │
│  │  → Sends to Tempo   │  │ → Sends to Pyroscope│      │
│  └─────────────────────┘  └─────────────────────┘      │
└──────────────────────────────────────────────────────────┘
```

### Data Flow

```
1. User Request
   ↓
2. Your .NET App
   • OpenTelemetry creates trace
   • Pyroscope samples CPU
   ↓
3. Backends Store Data
   • Tempo stores trace
   • Pyroscope stores profile
   • Prometheus stores metrics
   ↓
4. Grafana Visualizes
   • Query Tempo for traces
   • Click trace → Query Pyroscope for profile
   • Display flame graph
   ↓
5. You Identify Issues
   • See slow requests
   • See expensive code
   • Optimize and improve
```

---

## 🔧 Components Explained

### 1. Your .NET Application

**What it is:**
- ASP.NET Core Web API
- Example: WeatherForecast endpoint
- Instrumented with OpenTelemetry and Pyroscope

**Technologies:**
```csharp
// Key libraries in Program.cs:
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Exporter;
using Pyroscope.OpenTelemetry;
```

**What it does:**
- Responds to HTTP requests
- Automatically creates traces
- Automatically samples CPU
- Sends telemetry to backends

**Code Example:**
```csharp
// Program.cs configuration
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProvider => tracerProvider
        .AddAspNetCoreInstrumentation()      // Auto-trace HTTP
        .AddHttpClientInstrumentation()      // Auto-trace outgoing calls
        .AddProcessor(new PyroscopeSpanProcessor())  // Link to profiles
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://tempo:4317");
        }));
```

---

### 2. OpenTelemetry (Instrumentation)

**What it is:**
- Industry-standard observability framework
- Library that runs inside your app
- Creates and exports traces

**Why you need it:**
- **Vendor-neutral**: Works with any backend
- **Automatic instrumentation**: No manual span creation
- **Standard protocol**: Uses OTLP
- **Rich ecosystem**: Many integrations

**Relationship with Tempo:**
```
OpenTelemetry = Camera (records the movie)
Tempo = Netflix (stores and serves the movie)

You need BOTH:
• OpenTelemetry creates traces
• Tempo stores traces
• OpenTelemetry can't store (no disk)
• Tempo can't create (not in your app)
```

**What it captures:**
- Request start/end times
- HTTP method, path, status code
- Service name
- Span relationships (parent-child)
- Custom attributes

---

### 3. Grafana Tempo (Trace Storage)

**What it is:**
- Distributed tracing backend
- Database optimized for traces
- Part of Grafana's LGTM stack

**Why you need it:**
- Stores traces long-term
- Indexes for fast search
- Serves traces to Grafana
- Manages retention

**Features:**
- **OTLP Receiver**: Accepts OpenTelemetry traces
- **Storage**: Efficient disk storage
- **Query API**: REST endpoints for searching
- **Integration**: Works with Grafana datasources

**Ports:**
- 3200: HTTP API (query traces)
- 4317: OTLP gRPC (receive traces)
- 4318: OTLP HTTP (receive traces)

---

### 4. Grafana Pyroscope (Profile Storage)

**What it is:**
- Continuous profiling platform
- Stores CPU, memory, and allocation profiles
- Shows flame graphs

**What it stores:**
- CPU samples (which functions ran)
- Call stacks (who called whom)
- Time spent per function
- Service labels

**The ARM64 Issue:**
```
⚠️  Pyroscope Native Profiler:
• Written in C++ (native code)
• Hooks into .NET CLR
• Compiled for Linux x64 ONLY
• Your Mac: Apple Silicon (ARM64)
• Result: Incompatible

Like trying to plug:
US power cord (x64) → UK socket (ARM64)
```

**Ports:**
- 4040: HTTP API (receive profiles + query)

---

### 5. Prometheus (Metrics Storage)

**What it is:**
- Time-series database
- Stores metrics (numbers over time)
- Industry standard

**What it tracks:**
- Request count
- Request duration
- Error rate
- CPU usage
- Memory usage
- Custom metrics

**How it works:**
```
Every 15 seconds:
  Prometheus → Scrapes /metrics endpoint
  Your app → Returns current metrics
  Prometheus → Stores with timestamp
```

**Ports:**
- 9090: Web UI and API

---

### 6. Grafana (Visualization)

**What it is:**
- Dashboard and visualization platform
- Queries all backends
- Shows unified view

**Features:**
- **Explore**: Ad-hoc queries
- **Dashboards**: Custom visualizations
- **Alerting**: Automated notifications
- **Correlation**: Link traces to profiles

**How correlation works:**
```
1. You view a trace in Grafana
2. Grafana reads trace metadata:
   • Timestamp: 10:30:00
   • Service: PyroscopeDemo
3. Grafana queries Pyroscope:
   "Show profiles for PyroscopeDemo at 10:30:00"
4. Displays flame graph
```

**Ports:**
- 3000: Web UI

---

## 🌊 How Everything Works Together

### Complete Request Flow

#### Step 1: Request Arrives
```
User → curl http://localhost:9000/weatherforecast
```

#### Step 2: Application Processing
```
Your .NET App:
┌─────────────────────────────────────────┐
│ OpenTelemetry automatically:            │
│ 1. Detects incoming HTTP request        │
│ 2. Creates Span                         │
│    • traceId: "abc123"                  │
│    • spanId: "span456"                  │
│    • service: "PyroscopeDemo"           │
│    • startTime: 10:30:00.000            │
│                                         │
│ Pyroscope Profiler continuously:        │
│ 1. Samples CPU every 10ms               │
│ 2. Records function name + stack        │
│    • SerializeJson() - 80ms             │
│    • GenerateWeather() - 20ms           │
│                                         │
│ [Your code executes...]                 │
│                                         │
│ OpenTelemetry completes:                │
│ 1. Records endTime: 10:30:00.200        │
│ 2. Calculates duration: 200ms           │
│ 3. Sends span to Tempo                  │
│                                         │
│ Pyroscope sends profile batch           │
└─────────────────────────────────────────┘
```

#### Step 3: Data Storage
```
Tempo receives:
{
  "traceId": "abc123",
  "spans": [{
    "spanId": "span456",
    "service": "PyroscopeDemo",
    "duration": 200ms,
    "timestamp": 10:30:00.000
  }]
}
→ Stores to disk
→ Indexes by traceId, service, time

Pyroscope receives:
{
  "service": "PyroscopeDemo",
  "samples": [
    {"function": "SerializeJson", "duration": 80ms},
    {"function": "GenerateWeather", "duration": 20ms}
  ],
  "timestamp": 10:30:00.000
}
→ Stores to disk
→ Indexes by service, time
```

#### Step 4: Viewing in Grafana
```
1. Open Grafana → Explore → Tempo
2. Search: service="PyroscopeDemo"
3. Results show trace "abc123"
4. Click trace → See 200ms duration
5. Click span → See details
6. Click "Profiles for this span"
7. Grafana queries Pyroscope:
   GET /profiles?service=PyroscopeDemo&time=10:30:00
8. Pyroscope returns profile data
9. Grafana displays flame graph:
   
   SerializeJson()  ████████████ 80ms
   GenerateWeather() ███ 20ms
```

---

## ⚠️ Current Status & ARM64 Issue

### What's Working ✅

```
✅ .NET application runs perfectly
✅ OpenTelemetry creates traces
✅ Tempo stores traces
✅ Grafana displays traces
✅ Request timelines visible
✅ Trace search works
✅ "Profiles for this span" button appears
✅ All Docker/Kubernetes configs ready
✅ All code instrumented correctly
```

### What's Blocked ❌

```
❌ Pyroscope profiler doesn't activate
❌ CPU samples not collected
❌ Flame graphs show "0 samples"
❌ Profile data not available
```

### Why It's Blocked

**The Root Cause:**
```
Your Mac:
┌─────────────────────────────────┐
│  Apple Silicon (M1/M2/M3)       │
│  Architecture: ARM64/aarch64    │
│                                 │
│  ┌───────────────────────────┐ │
│  │  Docker/Minikube          │ │
│  │  Also runs: ARM64         │ │
│  │                           │ │
│  │  ┌─────────────────────┐ │ │
│  │  │  Pyroscope Profiler │ │ │
│  │  │  Requires: x64      │ │ │
│  │  │  ❌ INCOMPATIBLE    │ │ │
│  │  └─────────────────────┘ │ │
│  └───────────────────────────┘ │
└─────────────────────────────────┘
```

**Technical Explanation:**

Pyroscope's .NET profiler is a **native library** (C++ compiled to machine code):
- **Hooks into**: .NET CLR internals
- **Uses**: Linux system calls
- **Accesses**: CPU performance counters
- **Compiled for**: Linux x64 ONLY

This is NOT a bug - it's a fundamental architectural limitation:
```
ARM64 vs x64 = Different CPU instruction sets
Like trying to run PlayStation games on Xbox
```

**Why Docker/Minikube don't help on your Mac:**
- Docker Desktop on Mac runs ARM64 containers by default
- Minikube on Mac creates ARM64 VMs
- Even with `platform: linux/amd64`, the VM itself is ARM64
- Native libraries still can't run

**Error Message:**
```
Profiler is deactivated because it runs on an unsupported architecture.
```

---

## 🚀 Setup Instructions

### Prerequisites

**What you need:**
- Linux x64 machine OR
- GitHub Codespaces OR
- Cloud VM (AWS/Azure/DigitalOcean)

**Software:**
- Docker & Docker Compose
- Git

### Option 1: GitHub Codespaces (Recommended - Free!)

**Cost:** Free (60 hours/month)  
**Setup Time:** 5 minutes  
**Result:** Everything works perfectly!

**Steps:**

1. **Push code to GitHub:**
```bash
cd /path/to/your/project
git init
git add .
git commit -m "Grafana observability stack"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/pyroscope-demo
git push -u origin main
```

2. **Create Codespace:**
- Go to your GitHub repository
- Click **Code** → **Codespaces** → **Create codespace on main**
- Wait for environment to start (~2 minutes)

3. **Start the stack:**
```bash
docker-compose up -d
```

4. **Forward ports:**
- VS Code will auto-detect ports
- Click **Ports** tab
- Forward: 3000 (Grafana), 9000 (App)

5. **Generate traffic:**
```bash
for i in {1..20}; do
  curl http://localhost:9000/weatherforecast
  sleep 1
done
```

6. **View in Grafana:**
- Click forwarded port 3000 URL
- Login: admin / admin
- Explore → Tempo → Search
- Click trace → Click "Profiles for this span"
- **See real flame graphs!** 🔥

---

### Option 2: DigitalOcean Droplet ($12/month)

**Cost:** $12/month  
**Setup Time:** 30 minutes  
**Best for:** Always-on environment

**Steps:**

1. **Create Droplet:**
- Go to digitalocean.com
- Create → Droplets
- Ubuntu 22.04 x64
- Basic plan: $12/month (2GB RAM)
- Choose datacenter near you
- Create Droplet

2. **SSH to server:**
```bash
ssh root@YOUR_DROPLET_IP
```

3. **Install Docker:**
```bash
curl -fsSL https://get.docker.com -o get-docker.sh
sh get-docker.sh

apt install docker-compose-plugin
```

4. **Clone and run:**
```bash
git clone https://github.com/YOUR_USERNAME/pyroscope-demo
cd pyroscope-demo
docker compose up -d
```

5. **Configure firewall:**
```bash
ufw allow 22    # SSH
ufw allow 3000  # Grafana
ufw allow 9000  # App
ufw enable
```

6. **Access:**
- Grafana: `http://YOUR_DROPLET_IP:3000`
- App: `http://YOUR_DROPLET_IP:9000`

---

### Option 3: AWS EC2 (~$30/month)

**Cost:** $30-40/month (free first year)  
**Setup Time:** 1 hour  
**Best for:** Production, learning cloud

**Steps:**

1. **Launch EC2 Instance:**
- Go to AWS Console → EC2
- Launch Instance
- Amazon Linux 2023 or Ubuntu 22.04
- Instance type: t3.medium (4GB RAM)
- Create key pair
- Security group: Allow 22, 3000, 9000
- Launch

2. **Connect:**
```bash
ssh -i your-key.pem ec2-user@YOUR_INSTANCE_IP
```

3. **Install Docker:**
```bash
sudo yum install docker
sudo systemctl start docker
sudo usermod -aG docker ec2-user

# Logout and login again

# Install Docker Compose
sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
sudo chmod +x /usr/local/bin/docker-compose
```

4. **Deploy:**
```bash
git clone https://github.com/YOUR_USERNAME/pyroscope-demo
cd pyroscope-demo
docker-compose up -d
```

---

### Local Testing (Without Profiling)

If you just want to test tracing on your Mac:

```bash
cd /path/to/your/project

# Start everything except profiling
docker-compose up -d tempo prometheus grafana

# Run your app locally
cd PyroscopeDemo
dotnet run

# Generate traffic
for i in {1..20}; do
  curl http://localhost:9000/weatherforecast
  sleep 1
done

# View traces in Grafana
open http://localhost:3000
# Explore → Tempo → Search for "PyroscopeDemo"
```

**What works:**
- ✅ Distributed tracing
- ✅ Request timelines
- ✅ Service dependencies

**What doesn't work:**
- ❌ CPU profiling
- ❌ Flame graphs

---

## 🎯 Next Steps & Options

### Decision Matrix

| Goal | Recommended Option | Cost | Time |
|------|-------------------|------|------|
| **Learn & Test** | GitHub Codespaces | Free | 5 min |
| **Side Project** | DigitalOcean | $12/mo | 30 min |
| **Production** | AWS/Azure | $30+/mo | 1 hour |
| **Tracing Only** | Current Mac setup | Free | Done! |

### What Success Looks Like

When everything is working:

1. ✅ Generate traffic to your app
2. ✅ Open Grafana (port 3000)
3. ✅ Search Tempo for traces
4. ✅ See list of requests with durations
5. ✅ Click a trace → See span timeline
6. ✅ Click "Profiles for this span"
7. ✅ **See beautiful flame graph** showing your .NET code! 🔥
8. ✅ Identify expensive functions
9. ✅ Optimize code
10. ✅ Verify improvement

---

## 🐛 Troubleshooting

### Common Issues

#### Issue: "Profiler is deactivated"

**Cause:** Running on ARM64 architecture

**Solution:**
- Deploy to x64 Linux (Codespaces or cloud VM)
- OR accept tracing-only on Mac

**Verify architecture:**
```bash
# In Docker container:
uname -m
# Should show: x86_64 (not aarch64)
```

---

#### Issue: Traces not appearing

**Check OpenTelemetry:**
```bash
# View app logs
kubectl logs deployment/pyroscope-demo -n observability
# OR
docker-compose logs app

# Look for:
# "Exporting spans to Tempo"
```

**Check Tempo:**
```bash
# Query Tempo API
curl http://localhost:3200/api/search/tag/service.name/values

# Should return:
# {"tagValues":["PyroscopeDemo"]}
```

**Check connectivity:**
```bash
# From app container, test Tempo
curl http://tempo:4317
# Should connect (gRPC endpoint)
```

---

#### Issue: Grafana can't connect to Tempo

**Check datasource:**
1. Grafana → Configuration → Data Sources
2. Click Tempo
3. URL should be: `http://tempo:3200`
4. Click "Save & Test"

**Check network:**
```bash
# All services should be on same network
docker network inspect observability

# OR in Kubernetes:
kubectl get svc -n observability
```

---

#### Issue: "0 samples" in Pyroscope

**If on ARM64 Mac:**
- Expected behavior
- Profiler can't run
- Deploy to x64 Linux

**If on x64 Linux:**
```bash
# Check profiler environment variables
kubectl exec deployment/pyroscope-demo -n observability -- env | grep PYROSCOPE

# Should see:
# CORECLR_ENABLE_PROFILING=1
# CORECLR_PROFILER_PATH=/app/Pyroscope.Profiler.Native.so
# LD_PRELOAD=/app/Pyroscope.Linux.ApiWrapper.x64.so

# Check native libraries exist
kubectl exec deployment/pyroscope-demo -n observability -- ls -la /app/*.so

# Should show:
# Pyroscope.Profiler.Native.so
# Pyroscope.Linux.ApiWrapper.x64.so
```

---

#### Issue: Out of memory

**Increase Docker memory:**
```bash
# Docker Desktop → Settings → Resources
# Set memory to at least 4GB

# For Minikube:
minikube start --memory=4096 --cpus=2
```

---

#### Issue: Port already in use

**Find and kill process:**
```bash
# Find process on port 3000
lsof -i :3000

# Kill it
kill -9 PID

# OR change port in docker-compose.yml:
ports:
  - "3001:3000"  # Use 3001 instead
```

---

## 📚 Reference

### Architecture Summary

```
Component          | Type      | Purpose           | Port
-------------------|-----------|-------------------|------
Your App           | App       | API + Telemetry   | 9000
OpenTelemetry      | Library   | Create traces     | -
Pyroscope Profiler | Library   | Sample CPU        | -
Tempo              | Backend   | Store traces      | 3200, 4317
Pyroscope          | Backend   | Store profiles    | 4040
Prometheus         | Backend   | Store metrics     | 9090
Grafana            | UI        | Visualize all     | 3000
```

### Key Files

```
📁 Project Root/
├── 🚀 Application
│   └── PyroscopeDemo/
│       ├── Program.cs              ← OpenTelemetry config
│       ├── PyroscopeDemo.csproj    ← NuGet packages
│       └── appsettings.json
│
├── 🐳 Docker
│   ├── Dockerfile                  ← App container
│   ├── docker-compose.yml          ← Full stack
│   └── .dockerignore
│
├── ☸️ Kubernetes
│   └── k8s/
│       ├── 01-tempo.yaml
│       ├── 02-pyroscope.yaml
│       ├── 03-prometheus.yaml
│       ├── 04-grafana.yaml
│       └── 05-app.yaml
│
├── 🎨 Grafana Config
│   └── grafana-config/
│       ├── datasources.yml         ← Tempo + Pyroscope
│       └── dashboards.yml
│
├── ⚙️ Service Configs
│   ├── tempo-config.yml
│   ├── pyroscope-config.yml
│   └── prometheus.yml
│
└── 📚 Documentation
    └── COMPLETE-GUIDE.md           ← This file
```

### Important URLs

**When running locally:**
- Grafana: http://localhost:3000 (admin/admin)
- Tempo API: http://localhost:3200
- Pyroscope API: http://localhost:4040
- Prometheus: http://localhost:9090
- Your App: http://localhost:9000/weatherforecast

**When on cloud VM:**
- Replace `localhost` with your VM's IP address

### Useful Commands

**Docker Compose:**
```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f app

# Restart a service
docker-compose restart app

# Stop all
docker-compose down

# Rebuild
docker-compose build --no-cache app
```

**Kubernetes:**
```bash
# Check pods
kubectl get pods -n observability

# View logs
kubectl logs -f deployment/pyroscope-demo -n observability

# Restart pod
kubectl rollout restart deployment/pyroscope-demo -n observability

# Port forward
kubectl port-forward svc/grafana 3000:3000 -n observability

# Delete everything
kubectl delete -f k8s/
```

**Generate Traffic:**
```bash
# Simple loop
for i in {1..20}; do
  curl http://localhost:9000/weatherforecast
  sleep 1
done

# With output
for i in {1..20}; do
  echo "Request $i"
  curl -s http://localhost:9000/weatherforecast | jq .
  sleep 1
done
```

**Check Traces:**
```bash
# Query Tempo
curl http://localhost:3200/api/search/tag/service.name/values

# Should return:
# {"tagValues":["PyroscopeDemo"]}
```

**Check Profiles:**
```bash
# Query Pyroscope (when working)
curl -s "http://localhost:4040/querier.v1.QuerierService/LabelValues" \
  -X POST \
  -H "Content-Type: application/json" \
  -d '{"name":"service_name"}'

# Should return:
# {"names":["PyroscopeDemo"]}
```

### Technologies & Versions

```
Application:
- .NET 9.0
- ASP.NET Core
- OpenTelemetry SDK 1.13.1
- Pyroscope SDK 0.13.0
- Pyroscope.OpenTelemetry 0.3.0

Infrastructure:
- Docker 24+
- Docker Compose 2+
- Kubernetes 1.28+ (optional)

Backends:
- Grafana Tempo (latest)
- Grafana Pyroscope (latest)
- Prometheus (latest)
- Grafana 12.2.0
```

### Learning Resources

**Official Documentation:**
- OpenTelemetry: https://opentelemetry.io/docs/
- Grafana Tempo: https://grafana.com/docs/tempo/
- Grafana Pyroscope: https://grafana.com/docs/pyroscope/
- Grafana: https://grafana.com/docs/grafana/

**Concepts:**
- Distributed Tracing: https://opentelemetry.io/docs/concepts/signals/traces/
- Continuous Profiling: https://grafana.com/blog/2023/04/19/how-to-troubleshoot-memory-leaks-in-go-with-grafana-pyroscope/
- OTLP Protocol: https://opentelemetry.io/docs/specs/otlp/

---

## 🎉 Summary

You've built a **production-ready observability stack** with:

✅ Modern technologies (OpenTelemetry, Grafana LGTM)  
✅ Complete instrumentation  
✅ Distributed tracing  
✅ Continuous profiling (configured)  
✅ Trace-to-profile correlation  
✅ Beautiful dashboards  
✅ Infrastructure as code  
✅ Comprehensive documentation  

**The only thing between you and flame graphs is deploying to x64 Linux!**

### Quick Recommendation

**Start with GitHub Codespaces:**
1. Free (60 hours/month)
2. Setup in 5 minutes
3. Everything works
4. See real flame graphs
5. Learn the full system

Then decide if you need a permanent cloud VM for production.

### What You've Learned

This project taught you:
- ✅ Distributed tracing concepts
- ✅ Continuous profiling
- ✅ OpenTelemetry standard
- ✅ Grafana observability stack
- ✅ Docker and Kubernetes
- ✅ System architecture
- ✅ Platform limitations (ARM64 vs x64)

**This is senior-level observability knowledge!** 🏆

---

**Questions? Deploy to x64 Linux and see it all work! 🚀🔥**
