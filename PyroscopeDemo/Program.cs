using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using Pyroscope;
using Pyroscope.OpenTelemetry;

// Create ActivitySource for custom tracing
using var activitySource = new ActivitySource("PyroscopeDemo");

// Create Meter for custom metrics
using var meter = new Meter("PyroscopeDemo");

// Define custom metrics
var requestCounter = meter.CreateCounter<long>("http_requests_total", "requests", "Total number of HTTP requests");
var requestDuration = meter.CreateHistogram<double>("http_request_duration_ms", "milliseconds", "HTTP request duration");
var fibonacciCounter = meter.CreateCounter<long>("fibonacci_calculations_total", "calculations", "Total Fibonacci calculations");
var fibonacciDuration = meter.CreateHistogram<double>("fibonacci_duration_ms", "milliseconds", "Fibonacci calculation duration");
var memoryAllocations = meter.CreateCounter<long>("memory_allocations_bytes", "bytes", "Total memory allocations");

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure OpenTelemetry Tracing and Metrics
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resourceBuilder => resourceBuilder
        .AddService("PyroscopeDemo", "1.0.0")
        .AddAttributes(new Dictionary<string, object>
        {
            ["environment"] = "development",
            ["service.instance.id"] = Environment.MachineName,
            ["deployment.environment"] = "local"
        }))
    .WithTracing(tracingBuilder =>
    {
        tracingBuilder
            .AddAspNetCoreInstrumentation(options =>
            {
                // Enrich spans with additional information
                options.EnrichWithHttpRequest = (activity, request) =>
                {
                    activity.SetTag("http.request.size", request.ContentLength);
                    activity.SetTag("user_agent", request.Headers.UserAgent.ToString());
                };
                
                options.EnrichWithHttpResponse = (activity, response) =>
                {
                    activity.SetTag("http.response.size", response.ContentLength);
                };
                
                // Filter out health check requests (optional)
                options.Filter = context => !context.Request.Path.Value?.Contains("/health") ?? true;
            })
            .AddHttpClientInstrumentation()
            .AddSource("PyroscopeDemo") // Add our custom activity source
            .AddProcessor(new PyroscopeSpanProcessor()) // Span profiles for trace-to-profile correlation
            .AddConsoleExporter() // For development - see traces in console
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("http://localhost:4317");
            }); // Send traces via OTLP to Tempo
    })
    .WithMetrics(metricsBuilder =>
    {
        metricsBuilder
            .AddAspNetCoreInstrumentation() // HTTP metrics
            .AddRuntimeInstrumentation() // .NET runtime metrics
            .AddMeter("PyroscopeDemo") // Our custom metrics
            .AddConsoleExporter(); // Export metrics to console for now
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Add metrics endpoint
app.MapGet("/metrics", () =>
{
    // Simple metrics endpoint for demonstration
    var metrics = new
    {
        timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        uptime_seconds = Environment.TickCount64 / 1000,
        working_set_bytes = GC.GetTotalMemory(false),
        gc_collections = new
        {
            gen0 = GC.CollectionCount(0),
            gen1 = GC.CollectionCount(1),
            gen2 = GC.CollectionCount(2)
        }
    };
    
    return metrics;
}).WithName("GetMetrics");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    using var activity = activitySource.StartActivity("GetWeatherForecast");
    activity?.SetTag("operation.name", "weather-forecast");
    activity?.SetTag("forecast.days", 5);
    
    var stopwatch = Stopwatch.StartNew();
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Starting WeatherForecast endpoint");
    
    // Increment request counter
    requestCounter.Add(1, new KeyValuePair<string, object?>("endpoint", "weatherforecast"), 
                           new KeyValuePair<string, object?>("method", "GET"));
    
    using var dataGenerationActivity = activitySource.StartActivity("GenerateWeatherData");
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    dataGenerationActivity?.Stop();
    
    // Simulate some processing time to see profiling data
    using var processingActivity = activitySource.StartActivity("ProcessingDelay");
    processingActivity?.SetTag("delay.ms", 50);
    Thread.Sleep(50);
    processingActivity?.Stop();
    
    stopwatch.Stop();
    
    // Record metrics
    requestDuration.Record(stopwatch.ElapsedMilliseconds, 
        new KeyValuePair<string, object?>("endpoint", "weatherforecast"),
        new KeyValuePair<string, object?>("method", "GET"));
    
    activity?.SetTag("duration.ms", stopwatch.ElapsedMilliseconds);
    activity?.SetTag("forecast.count", forecast.Length);
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] WeatherForecast completed in {stopwatch.ElapsedMilliseconds}ms");
    
    return forecast;
})
.WithName("GetWeatherForecast");

// Add a CPU-intensive endpoint for better profiling demonstration
app.MapGet("/cpu-intensive", () =>
{
    using var activity = activitySource.StartActivity("CpuIntensiveOperation");
    activity?.SetTag("operation.type", "fibonacci");
    activity?.SetTag("fibonacci.n", 35);
    
    var stopwatch = Stopwatch.StartNew();
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Starting CPU-intensive operation");
    
    // Increment request counter
    requestCounter.Add(1, new KeyValuePair<string, object?>("endpoint", "cpu-intensive"), 
                           new KeyValuePair<string, object?>("method", "GET"));
    
    var result = CalculateFibonacci(35);
    
    stopwatch.Stop();
    
    // Record metrics
    requestDuration.Record(stopwatch.ElapsedMilliseconds, 
        new KeyValuePair<string, object?>("endpoint", "cpu-intensive"),
        new KeyValuePair<string, object?>("method", "GET"));
        
    fibonacciCounter.Add(1, new KeyValuePair<string, object?>("n", 35));
    fibonacciDuration.Record(stopwatch.ElapsedMilliseconds);
    
    activity?.SetTag("duration.ms", stopwatch.ElapsedMilliseconds);
    activity?.SetTag("result", result);
    activity?.SetTag("performance.category", "high-cpu");
    
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] CPU-intensive operation completed in {stopwatch.ElapsedMilliseconds}ms, Result: {result}");
    
    return new { 
        Result = result, 
        Message = "CPU-intensive operation completed", 
        Duration = $"{stopwatch.ElapsedMilliseconds}ms",
        TraceId = Activity.Current?.TraceId.ToString(),
        SpanId = Activity.Current?.SpanId.ToString()
    };
})
.WithName("GetCpuIntensive");

// Add a memory allocation endpoint
app.MapGet("/memory-test", () =>
{
    using var activity = activitySource.StartActivity("MemoryAllocationTest");
    activity?.SetTag("operation.type", "memory-allocation");
    activity?.SetTag("allocation.count", 1000);
    activity?.SetTag("allocation.size_per_item", 1024);
    
    var stopwatch = Stopwatch.StartNew();
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Starting memory allocation test");
    
    // Increment request counter
    requestCounter.Add(1, new KeyValuePair<string, object?>("endpoint", "memory-test"), 
                           new KeyValuePair<string, object?>("method", "GET"));
    
    var data = new List<byte[]>();
    using var allocationActivity = activitySource.StartActivity("AllocateMemoryArrays");
    
    for (int i = 0; i < 1000; i++)
    {
        data.Add(new byte[1024]); // Allocate 1KB per iteration
        
        // Add span events for significant allocations
        if (i % 200 == 0)
        {
            activity?.AddEvent(new ActivityEvent($"Allocated {i + 1} arrays", DateTimeOffset.Now));
        }
    }
    allocationActivity?.Stop();
    
    stopwatch.Stop();
    
    // Record metrics
    requestDuration.Record(stopwatch.ElapsedMilliseconds, 
        new KeyValuePair<string, object?>("endpoint", "memory-test"),
        new KeyValuePair<string, object?>("method", "GET"));
        
    memoryAllocations.Add(data.Count * 1024, 
        new KeyValuePair<string, object?>("operation", "memory-test"));
    
    activity?.SetTag("duration.ms", stopwatch.ElapsedMilliseconds);
    activity?.SetTag("total_memory_allocated", data.Count * 1024);
    activity?.SetTag("performance.category", "high-memory");
    
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Memory allocation test completed in {stopwatch.ElapsedMilliseconds}ms");
    
    return new { 
        AllocatedArrays = data.Count, 
        TotalMemory = data.Count * 1024, 
        Duration = $"{stopwatch.ElapsedMilliseconds}ms",
        TraceId = Activity.Current?.TraceId.ToString(),
        SpanId = Activity.Current?.SpanId.ToString()
    };
})
.WithName("GetMemoryTest");

app.Run();

// Helper method for CPU-intensive operation
long CalculateFibonacci(int n)
{
    using var activity = activitySource.StartActivity($"Fibonacci-{n}");
    activity?.SetTag("fibonacci.input", n);
    
    var stopwatch = Stopwatch.StartNew();
    long result;
    
    if (n <= 1) 
    {
        result = n;
        activity?.SetTag("fibonacci.base_case", true);
    }
    else
    {
        activity?.SetTag("fibonacci.recursive", true);
        
        // Add span events for deeper recursion levels
        if (n > 30)
        {
            activity?.AddEvent(new ActivityEvent($"Deep recursion: calculating Fibonacci({n})", DateTimeOffset.Now));
        }
        
        result = CalculateFibonacci(n - 1) + CalculateFibonacci(n - 2);
    }
    
    stopwatch.Stop();
    activity?.SetTag("duration.ms", stopwatch.ElapsedMilliseconds);
    activity?.SetTag("result", result);
    
    if (stopwatch.ElapsedMilliseconds > 10) // Only log slow operations
    {
        Console.WriteLine($"Fibonacci({n}) took {stopwatch.ElapsedMilliseconds}ms");
        activity?.SetTag("performance.slow", true);
    }
    
    return result;
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
