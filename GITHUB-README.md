# 🔥 .NET Observability Stack with Grafana Pyroscope & Tempo

> Building a complete distributed tracing and continuous profiling system for .NET applications

## 🎯 What I Built

This project implements a **production-ready observability stack** that connects distributed tracing with continuous profiling. When you click on a trace in Grafana, you can instantly see the CPU flame graph for that exact request - making performance debugging incredibly powerful.

### The Problem I Wanted to Solve

As a developer, when my API is slow, I want to know:
- **Which exact request** was slow?
- **What code** was running during that request?
- **Where exactly** is the bottleneck?

Traditional logging can't answer these questions. I needed deep visibility into my application's behavior.

### The Solution

I built an observability stack that provides:

- 📊 **Distributed Tracing** - See the complete timeline of every request
- 🔥 **CPU Profiling** - Identify which functions consume CPU time
- 🔗 **Trace-to-Profile Correlation** - Click a slow trace → See the exact CPU profile
- 📈 **Metrics Collection** - Track request rates, errors, and latencies  
- 🎨 **Unified Dashboards** - Everything visualized in Grafana

## 🏗️ Architecture

### Technology Stack

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Application** | .NET 9.0 Web API | The app I'm monitoring |
| **Instrumentation** | OpenTelemetry | Creates traces automatically |
| **Trace Storage** | Grafana Tempo | Stores distributed traces |
| **Profile Storage** | Grafana Pyroscope | Stores CPU profiles |
| **Metrics** | Prometheus | Stores metrics data |
| **Visualization** | Grafana | Unified dashboard |
| **Deployment** | Docker Compose / Kubernetes | Infrastructure |

### How It Works

```
┌──────────────────────────────────────────────────────────┐
│                    🌐 GRAFANA UI                         │
│         Click trace → See CPU flame graph                │
└──────────────────┬───────────────────────────────────────┘
                   │ Queries data
         ┌─────────┼─────────┐
         ↓         ↓         ↓
    ┏━━━━━━━┓ ┏━━━━━━━━┓ ┏━━━━━━━━━┓
    ┃ TEMPO ┃ ┃PYROSCOPE┃ ┃PROMETHEUS┃
    ┃(Traces)┃ ┃(Profiles)┃ ┃(Metrics) ┃
    ┗━━━━━━━┛ ┗━━━━━━━━┛ ┗━━━━━━━━━┛
         ↑         ↑         ↑
         └─────────┼─────────┘
                   │ Sends telemetry
    ┌──────────────┴─────────────────┐
    │      .NET APPLICATION          │
    │  OpenTelemetry + Pyroscope     │
    └────────────────────────────────┘
```

### Data Flow

1. **User makes request** → My .NET API
2. **OpenTelemetry automatically creates trace** with span IDs, timings
3. **Pyroscope profiler samples CPU** every 10ms during the request
4. **Trace sent to Tempo** via OTLP protocol (port 4317)
5. **Profile sent to Pyroscope** via HTTP (port 4040)
6. **Grafana queries both** and correlates them by timestamp + service name
7. **I click "Profiles for this span"** and see the exact CPU usage for that trace!

## 🚀 Quick Start

### Prerequisites

- Linux x64 machine OR GitHub Codespaces OR Cloud VM
- Docker & Docker Compose installed
- Git

> **Note:** Pyroscope's .NET profiler requires Linux x64. It won't work on macOS ARM64 (Apple Silicon) or Windows. I recommend using GitHub Codespaces (free) or a cloud VM.

### Setup on GitHub Codespaces (Free - Recommended!)

1. **Fork this repository**

2. **Create a Codespace:**
   - Click **Code** → **Codespaces** → **Create codespace on main**
   - Wait ~2 minutes for environment setup

3. **Start the stack:**
   ```bash
   docker-compose up -d
   ```

4. **Generate test traffic:**
   ```bash
   for i in {1..20}; do
     curl http://localhost:9000/weatherforecast
     sleep 1
   done
   ```

5. **Open Grafana:**
   - Forward port 3000 (VS Code does this automatically)
   - Navigate to the forwarded URL
   - Login: `admin` / `admin`

6. **View traces and profiles:**
   - Go to **Explore** → Select **Tempo** datasource
   - Click **Search** → Select service: **PyroscopeDemo**
   - Click on any trace
   - Click **"Profiles for this span"** button
   - **See the flame graph!** 🔥

### Setup on Cloud VM (DigitalOcean/AWS/Azure)

1. **Create Ubuntu 22.04 x64 instance**

2. **Install Docker:**
   ```bash
   curl -fsSL https://get.docker.com -o get-docker.sh
   sh get-docker.sh
   ```

3. **Clone and run:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/pyroscope-demo
   cd pyroscope-demo
   docker-compose up -d
   ```

4. **Access Grafana:**
   ```
   http://YOUR_VM_IP:3000
   ```

## 📝 Implementation Details

### .NET Application Configuration

I configured OpenTelemetry in `Program.cs` to automatically instrument my application:

```csharp
using OpenTelemetry;
using OpenTelemetry.Trace;
using Pyroscope.OpenTelemetry;

builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProvider => tracerProvider
        .AddAspNetCoreInstrumentation()      // Auto-trace HTTP requests
        .AddHttpClientInstrumentation()      // Auto-trace HTTP clients
        .AddProcessor(new PyroscopeSpanProcessor())  // Link to profiles!
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://tempo:4317");
            options.Protocol = OtlpExportProtocol.Grpc;
        }));
```

**Key NuGet Packages:**
- `OpenTelemetry.Extensions.Hosting` (1.13.1)
- `OpenTelemetry.Exporter.OpenTelemetryProtocol` (1.13.1)
- `OpenTelemetry.Instrumentation.AspNetCore` (1.13.1)
- `Pyroscope.OpenTelemetry` (0.3.0)
- `Pyroscope` (0.13.0)

### Grafana Correlation Configuration

In `grafana-config/datasources.yml`, I configured Tempo to link traces with profiles:

```yaml
datasources:
  - name: Tempo
    type: tempo
    access: proxy
    url: http://tempo:3200
    jsonData:
      tracesToProfiles:
        datasourceUid: pyroscope
        tags: ['service.name', 'span.id']
        profileTypeId: 'process_cpu:cpu:nanoseconds:cpu:nanoseconds'
        customQuery: true
        query: 'process_cpu:cpu:nanoseconds:cpu:nanoseconds{service_name="${__span.tags["service.name"]}"}'
```

This enables the "Profiles for this span" button in Grafana's trace view!

### Docker Compose Stack

My `docker-compose.yml` orchestrates all services:

```yaml
services:
  tempo:          # Trace storage
  pyroscope:      # Profile storage  
  prometheus:     # Metrics storage
  grafana:        # Visualization
  app:            # My .NET application
```

All services communicate on the `observability` network, with proper volume mounts for persistence.

## 🎓 What I Learned

### Why Both OpenTelemetry and Tempo?

I initially wondered why I needed both. Here's what I learned:

**OpenTelemetry** = The camera (creates traces inside my app)
- Runs as a library in my application
- Automatically captures HTTP requests, database calls, etc.
- Can't store traces (no database)

**Tempo** = The storage (saves traces for querying)
- Runs as a separate service
- Stores traces on disk efficiently
- Provides query API for Grafana
- Can't create traces (not in my app)

**You need both!** OpenTelemetry creates, Tempo stores. They work together.

### The ARM64 Challenge

I developed this on my MacBook with Apple Silicon (ARM64), and hit a major limitation:

**Pyroscope's .NET profiler only works on Linux x64.** 

The profiler is a native C++ library that hooks into the .NET CLR using platform-specific APIs. It's compiled only for Linux x64, not for ARM64 or macOS.

Even Docker Desktop on Mac runs ARM64 containers by default, so the profiler won't activate there either.

**My solution:** Deploy to GitHub Codespaces or a cloud VM with x64 Linux. This gave me the full experience with working CPU profiling.

### Key Insights

1. **Traces show the "what" and "when"** - Which requests happened and their timeline
2. **Profiles show the "why"** - Why a request was slow (which code used CPU)
3. **Correlation is the magic** - Linking them together makes debugging powerful
4. **Platform matters** - Native profilers have architectural requirements
5. **Free options exist** - GitHub Codespaces is perfect for learning and development

## 📊 What Success Looks Like

When everything is working correctly:

1. ✅ Make requests to my application
2. ✅ See traces appear in Grafana Tempo
3. ✅ Click on a trace to see span timeline
4. ✅ Click "Profiles for this span" button
5. ✅ See beautiful flame graph showing my C# code
6. ✅ Identify expensive functions (e.g., JSON serialization)
7. ✅ Optimize the code
8. ✅ Deploy and verify improvement with new traces/profiles

## 🐛 Troubleshooting

### Traces Not Appearing

**Check OpenTelemetry is exporting:**
```bash
docker-compose logs app | grep -i "otlp\|tempo\|export"
```

**Verify Tempo is receiving:**
```bash
curl http://localhost:3200/api/search/tag/service.name/values
# Should return: {"tagValues":["PyroscopeDemo"]}
```

### Profiles Not Appearing

**Check profiler is active:**
```bash
docker-compose logs app | grep -i "profiler\|pyroscope"
# Should see: "Pyroscope profiler initialized"
```

**Verify architecture:**
```bash
docker exec -it <app-container> uname -m
# Must show: x86_64 (NOT aarch64)
```

### Grafana Can't Connect

**Test datasource connections:**
1. Grafana → Configuration → Data Sources
2. Click on Tempo → "Save & Test"
3. Click on Pyroscope → "Save & Test"

Both should show green "Data source is working" message.

## 📁 Project Structure

```
.
├── PyroscopeDemo/              # .NET 9.0 Web API
│   ├── Program.cs              # OpenTelemetry configuration
│   └── PyroscopeDemo.csproj    # NuGet packages
│
├── grafana-config/             # Grafana configuration
│   ├── datasources.yml         # Tempo + Pyroscope datasources
│   └── dashboards.yml          # Dashboard provisioning
│
├── k8s/                        # Kubernetes manifests
│   ├── 01-tempo.yaml           # Tempo deployment
│   ├── 02-pyroscope.yaml       # Pyroscope deployment
│   ├── 03-prometheus.yaml      # Prometheus deployment
│   ├── 04-grafana.yaml         # Grafana deployment
│   └── 05-app.yaml             # Application deployment
│
├── docker-compose.yml          # Full stack orchestration
├── Dockerfile                  # .NET app container
├── tempo-config.yml            # Tempo configuration
├── pyroscope-config.yml        # Pyroscope configuration
├── prometheus.yml              # Prometheus scrape config
│
└── docs/                       # Technical documentation
    └── guides/                 # Comprehensive guides
```

## 🔧 Technology Deep Dive

### OpenTelemetry Protocol (OTLP)

I used OTLP as the standard protocol for sending traces:
- **Port 4317:** gRPC (more efficient, binary protocol)
- **Port 4318:** HTTP (more compatible, JSON)

OTLP is vendor-neutral, meaning I can swap Tempo for Jaeger or Zipkin without changing my app code.

### Pyroscope Span Processor

The `PyroscopeSpanProcessor` is the key to correlation. It:
1. Intercepts each span created by OpenTelemetry
2. Adds profiler metadata (service name, span ID)
3. Tells Pyroscope to sample CPU during this span
4. Tags the profile with span information

This allows Grafana to query: "Show me the profile for this span ID"

### Tempo Storage

Tempo uses a columnar storage format optimized for traces:
- Fast trace ID lookups
- Efficient span storage
- Configurable retention policies
- S3/GCS backend support for production

## 🌟 Use Cases

This observability stack is perfect for:

- **Performance debugging** - Find why endpoints are slow
- **Production monitoring** - Track live application behavior
- **Code optimization** - Identify hot paths and bottlenecks
- **Incident response** - Quickly diagnose issues with correlated data
- **Learning** - Understand how distributed tracing works

## 🚦 Next Steps

To take this further, I plan to:

1. **Add custom instrumentation** - Manual spans for specific business logic
2. **Create custom dashboards** - Visualize key metrics for my use case
3. **Set up alerting** - Get notified of slow requests or errors
4. **Add more services** - Demonstrate cross-service tracing
5. **Production hardening** - Authentication, TLS, resource limits

## 📚 Resources

**Documentation:**
- [Complete Guide](docs/guides/COMPLETE-GUIDE.md) - Everything in detail
- [Architecture Explained](docs/guides/ARCHITECTURE-EXPLAINED.md) - Deep technical overview
- [Decision Guide](docs/guides/DECISION-GUIDE.md) - Deployment options

**Official Docs:**
- [OpenTelemetry .NET](https://opentelemetry.io/docs/instrumentation/net/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [Pyroscope .NET SDK](https://github.com/pyroscope-io/pyroscope-dotnet)

## 🙏 Acknowledgments

This project combines multiple open-source technologies:
- OpenTelemetry community for amazing instrumentation
- Grafana Labs for Tempo, Pyroscope, and Grafana
- .NET team for excellent runtime and tooling
- Docker for making deployment simple

## 📄 License

This project is open source and available for learning and adaptation.

---

## 💬 Contact

If you have questions about this implementation or want to discuss observability for .NET:

- Open an issue in this repository
- Check the [detailed documentation](docs/guides/COMPLETE-GUIDE.md)

Built with ❤️ to understand distributed tracing and continuous profiling.

---

**⭐ If this helped you understand observability, please star the repo!**
