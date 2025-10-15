# 🔥 .NET Observability Stack with Grafana Pyroscope & Tempo

> Building a complete distributed tracing and continuous profiling system for .NET applications

## 🎯 What This Project Does

This is a **production-ready observability stack** that connects distributed tracing with continuous profiling. Click on a trace in Grafana → instantly see the CPU flame graph for that exact request. This makes performance debugging incredibly powerful!

**Features:**
- 📊 **Distributed Tracing** - Complete request timelines
- 🔥 **CPU Profiling** - Identify performance bottlenecks
- 🔗 **Trace-to-Profile Correlation** - Click trace → See flame graph
- 📈 **Metrics** - Application performance tracking
- 🎨 **Unified Dashboard** - Everything in Grafana

---

## 📖 Documentation

### 🌟 **Main Documentation**
👉 **[GITHUB-README.md](GITHUB-README.md)** 👈 - **Complete project guide** (start here!)
- Personal story and motivation
- Architecture explained
- Setup instructions
- Troubleshooting

### � **Technical Deep Dive**
- **[Complete Guide](docs/guides/COMPLETE-GUIDE.md)** - Everything in one comprehensive document
- **[Architecture Explained](docs/guides/ARCHITECTURE-EXPLAINED.md)** - Deep technical details for beginners
- **[Decision Guide](docs/guides/DECISION-GUIDE.md)** - Choose your deployment platform

---

## ⚡ Quick Overview

### What This Is

A **complete observability stack** providing:

- 📊 **Distributed Tracing** - Request timelines and flow
- 🔥 **CPU Profiling** - Identify performance bottlenecks  
- 🔗 **Trace-to-Profile Correlation** - Click trace → See flame graph
- 📈 **Metrics** - Application performance tracking
- 🎨 **Unified Dashboards** - All data in Grafana

### Current Status

✅ **Working:**
- .NET app with OpenTelemetry
- Distributed tracing (Tempo)
- Grafana dashboards
- All infrastructure code

⚠️ **Limitation:**
- CPU profiling requires **Linux x64**
- Your Mac is **ARM64** → Incompatible
- **Solution:** Deploy to GitHub Codespaces (free) or Cloud VM

---

## � Quick Start

### For Complete Beginners

1. Read **[GITHUB-README.md](GITHUB-README.md)** (10 min) - Project overview
2. Read **[docs/guides/COMPLETE-GUIDE.md](docs/guides/COMPLETE-GUIDE.md)** (30 min) - Full setup
3. Choose deployment option
4. Deploy and test!

### For Quick Setup

**Deploy to GitHub Codespaces (Free):**

```bash
# 1. Push to GitHub
git init
git add .
git commit -m "Observability stack"
git push

# 2. Create Codespace on GitHub
# 3. In Codespace terminal:
docker-compose up -d

# 4. Generate traffic:
for i in {1..20}; do curl http://localhost:9000/weatherforecast; sleep 1; done

# 5. Open Grafana:
# http://localhost:3000 (admin/admin)
# Explore → Tempo → Search → Click trace → "Profiles for this span" 🔥
```

**See real flame graphs in 5 minutes!**

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────┐
│    🌐 GRAFANA (Visualization)          │
│    Traces + Profiles + Correlation      │
└─────────────────────────────────────────┘
                ↓ Queries ↓
┌─────────────────────────────────────────┐
│     📦 BACKENDS (Storage)               │
│  📍 Tempo  🔥 Pyroscope  📊 Prometheus │
└─────────────────────────────────────────┘
                ↑ Sends ↑
┌─────────────────────────────────────────┐
│    🚀 YOUR .NET APP                     │
│  OpenTelemetry + Pyroscope SDK          │
└─────────────────────────────────────────┘
```

**How to Use:**

```bash
# Start the stack
docker-compose up -d

# Generate test traffic
for i in {1..20}; do
  curl http://localhost:9000/weatherforecast
  sleep 1
done

# Access Grafana
open http://localhost:3000
# Login: admin / admin
```

**View Correlation:**
1. Go to **Explore** → **Tempo**
2. Search for service: `PyroscopeDemo`
3. Click a trace → Click a span
4. Click **"Profiles for this span"** 🔥
5. See beautiful flame graphs!

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────┐
│    🌐 GRAFANA (Visualization)          │
│    Traces + Profiles + Correlation      │
└─────────────────────────────────────────┘
                ↓ Queries ↓
┌─────────────────────────────────────────┐
│     📦 BACKENDS (Storage)               │
│  📍 Tempo  🔥 Pyroscope  📊 Prometheus │
└─────────────────────────────────────────┘
                ↑ Sends ↑
┌─────────────────────────────────────────┐
│    🚀 YOUR .NET APP                     │
│    OpenTelemetry + Pyroscope Profiler   │
└─────────────────────────────────────────┘
```

---

## 📦 What's Included

### Application
- ✅ .NET 9.0 Web API
- ✅ OpenTelemetry instrumentation
- ✅ Pyroscope profiler integration
- ✅ OTLP exporter to Tempo

### Infrastructure
- ✅ Grafana Tempo (traces)
- ✅ Grafana Pyroscope (profiles)
- ✅ Prometheus (metrics)
- ✅ Grafana (dashboards)

### Deployment
- ✅ Docker Compose
- ✅ Kubernetes manifests
- ✅ Automated setup scripts

### Documentation
- ✅ 8 comprehensive guides
- ✅ Architecture explanations
- ✅ Troubleshooting steps
- ✅ Best practices

---

## 💡 Why This Matters

### Before (Traditional Monitoring)
```
"My API is slow!" 
❓ Which endpoint?
❓ Which code is slow?
❓ Database or CPU?
❓ Which request caused it?
```

### After (With This Stack)
```
"My API is slow!"
✅ See exact request in traces
✅ Click "Profiles for this span"
✅ Flame graph shows: JSON serialization 80%
✅ Optimize that function
✅ Deploy and verify improvement
```

---

## 🎓 What You'll Learn

- ✅ Distributed tracing concepts
- ✅ Continuous profiling
- ✅ OpenTelemetry standard
- ✅ Grafana ecosystem (Tempo, Pyroscope)
- ✅ Container orchestration
- ✅ Observability best practices

---

## 🚨 The ARM64 Issue Explained

**Problem:**
- Pyroscope .NET profiler = Native C++ library
- Compiled for: **Linux x64 only**
- Your Mac: **Apple Silicon (ARM64)**
- Result: Incompatible 😢

**It's like:**
```
US power plug (ARM64) + UK socket (x64) = Won't work
```

**Solution:**
Run on actual Linux x64 (cloud VM or Codespaces)

**Full explanation:** See [ARCHITECTURE-EXPLAINED.md](ARCHITECTURE-EXPLAINED.md)

---

## 🎯 Your Options

### Option 1: GitHub Codespaces (Free!)
- ✅ Free 60 hours/month
- ✅ Setup: 5 minutes
- ✅ Everything works
- 👉 **Best for learning**

### Option 2: Cloud VM ($12-30/mo)
- ✅ Always available
- ✅ Production-ready
- ✅ Full control
- 👉 **Best for real projects**

### Option 3: Current Setup (Free)
- ✅ Tracing works
- ❌ Profiling doesn't
- 👉 **Good enough for tracing-only**

**Detailed comparison:** See [DECISION-GUIDE.md](DECISION-GUIDE.md)

---

## 📊 Technologies Used

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **App** | .NET 9.0 + ASP.NET Core | Web API |
| **Tracing** | OpenTelemetry + Tempo | Distributed traces |
| **Profiling** | Pyroscope | CPU/memory profiles |
| **Metrics** | Prometheus | Time-series data |
| **Visualization** | Grafana | Dashboards |
| **Container** | Docker + Compose | Packaging |
| **Orchestration** | Kubernetes | Deployment |

---

## 🔧 Project Structure

```
Grafana pyroscope/
├── 📱 PyroscopeDemo/           - Your .NET app
├── 🐳 docker-compose.yml       - Full stack
├── ☸️  k8s/                    - Kubernetes manifests
├── 🎨 grafana-config/          - Dashboards + datasources
├── ⚙️  *-config.yml            - Service configurations
└── 📚 *.md                     - 8 comprehensive guides
```

---

## 🎯 Next Steps

1. **Read**: [ARCHITECTURE-EXPLAINED.md](ARCHITECTURE-EXPLAINED.md) to understand everything
2. **Decide**: [DECISION-GUIDE.md](DECISION-GUIDE.md) to choose your path
3. **Deploy**: On x64 Linux (Codespaces or Cloud VM)
4. **Enjoy**: Beautiful flame graphs! 🔥

---

## 📈 What Success Looks Like

When working on x64 Linux:

1. ✅ Generate traffic: `curl http://localhost:9000/weatherforecast`
2. ✅ Open Grafana: `http://localhost:3000`
3. ✅ Search Tempo for traces
4. ✅ Click a trace → Click a span
5. ✅ Click "Profiles for this span"
6. ✅ **See flame graph showing your .NET code!** 🎉

---

## 💪 You've Built Something Great!

This is **senior-level observability work**:
- Modern stack (OpenTelemetry, Grafana)
- Production-ready configuration
- Infrastructure as code
- Comprehensive documentation

**All you need is the right platform to run it!**

---

## 📞 Need Help?

- **New to this?** → Start with [ARCHITECTURE-EXPLAINED.md](ARCHITECTURE-EXPLAINED.md)
- **What to do?** → Read [DECISION-GUIDE.md](DECISION-GUIDE.md)
- **Quick ref?** → Check [VISUAL-SUMMARY.md](VISUAL-SUMMARY.md)
- **Status?** → See [PROJECT-STATUS.md](PROJECT-STATUS.md)

---

**Built with ❤️ using modern observability best practices**

🚀 **Ready to see your code profiled? Deploy to x64 Linux!** 🔥
