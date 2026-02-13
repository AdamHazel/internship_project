# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files first (better caching)
COPY ["cy_api.Api/cy_api.Api.csproj", "cy_api.Api/"]
COPY ["cy_api.Domain/cy_api.Domain.csproj", "cy_api.Domain/"]
COPY ["cy_api.Infrastructure/cy_api.Infrastructure.csproj", "cy_api.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "cy_api.Api/cy_api.Api.csproj"

# Copy the rest of the source code
COPY . .

# Publish the application
RUN dotnet publish "cy_api.Api/cy_api.Api.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Bind ASP.NET Core to port 8080 (DigitalOcean App Platform expectation)
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

# Create and use a non-root user
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

# Copy published output from build stage
COPY --from=build /app/publish .

# Start the application
ENTRYPOINT ["dotnet", "cy_api.Api.dll"]
