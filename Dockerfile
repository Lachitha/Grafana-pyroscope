FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY PyroscopeDemo/PyroscopeDemo.csproj ./
RUN dotnet restore

# Copy source code
COPY PyroscopeDemo/ ./
RUN dotnet publish -c Release -o /app

# Runtime image with Pyroscope profiler
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

# Copy Pyroscope native profiler libraries
COPY --from=pyroscope/pyroscope-dotnet:0.10.0-glibc /Pyroscope.Profiler.Native.so ./Pyroscope.Profiler.Native.so
COPY --from=pyroscope/pyroscope-dotnet:0.10.0-glibc /Pyroscope.Linux.ApiWrapper.x64.so ./Pyroscope.Linux.ApiWrapper.x64.so

# Copy application
COPY --from=build /app .

# Set Pyroscope environment variables
ENV PYROSCOPE_APPLICATION_NAME=PyroscopeDemo
ENV PYROSCOPE_SERVER_ADDRESS=http://pyroscope:4040
ENV PYROSCOPE_PROFILING_ENABLED=1
ENV PYROSCOPE_PROFILING_CPU_ENABLED=1
ENV PYROSCOPE_PROFILING_ALLOCATION_ENABLED=1
ENV PYROSCOPE_LABELS="service_name=PyroscopeDemo,environment=docker"

# Set CLR profiler environment variables (REQUIRED for .NET profiling)
ENV CORECLR_ENABLE_PROFILING=1
ENV CORECLR_PROFILER={BD1A650D-AC5D-4896-B64F-D6FA25D6B26A}
ENV CORECLR_PROFILER_PATH=/app/Pyroscope.Profiler.Native.so
ENV LD_PRELOAD=/app/Pyroscope.Linux.ApiWrapper.x64.so

# .NET 8+ diagnostics settings
ENV DOTNET_EnableDiagnostics=1
ENV DOTNET_EnableDiagnostics_Profiler=1

EXPOSE 8080
ENTRYPOINT ["dotnet", "PyroscopeDemo.dll"]