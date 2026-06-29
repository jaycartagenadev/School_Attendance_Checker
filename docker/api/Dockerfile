# ─────────────────────────────────────────────────────────────
# Multi-stage Dockerfile for SchoolAttendance.API
# Stage 1: Build  |  Stage 2: Publish  |  Stage 3: Runtime
# ─────────────────────────────────────────────────────────────

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY ["src/SchoolAttendance.API/SchoolAttendance.API.csproj", "src/SchoolAttendance.API/"]
COPY ["src/SchoolAttendance.Application/SchoolAttendance.Application.csproj", "src/SchoolAttendance.Application/"]
COPY ["src/SchoolAttendance.Domain/SchoolAttendance.Domain.csproj", "src/SchoolAttendance.Domain/"]
COPY ["src/SchoolAttendance.Infrastructure/SchoolAttendance.Infrastructure.csproj", "src/SchoolAttendance.Infrastructure/"]
COPY ["src/SchoolAttendance.Persistence/SchoolAttendance.Persistence.csproj", "src/SchoolAttendance.Persistence/"]

RUN dotnet restore "src/SchoolAttendance.API/SchoolAttendance.API.csproj"

# Copy all source
COPY . .

# Publish stage
FROM build AS publish
RUN dotnet publish "src/SchoolAttendance.API/SchoolAttendance.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage — minimal ASP.NET Core image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN addgroup --system --gid 1001 dotnet \
    && adduser --system --uid 1001 --ingroup dotnet dotnet

# Create log directory with proper permissions
RUN mkdir -p /app/logs && chown -R dotnet:dotnet /app

COPY --from=publish --chown=dotnet:dotnet /app/publish .

USER dotnet

EXPOSE 8080

ENTRYPOINT ["dotnet", "SchoolAttendance.API.dll"]
