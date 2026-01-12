# .NET 8 Microservices with Gateway

Small microservices solution demonstrating common patterns with an API Gateway, authentication, caching and minimal APIs — implemented with .NET 8 and C# 12.

## Overview
This repository contains a minimal, microservices demo intended for learning and small proofs-of-concept. It shows:
- API gateway routing with Ocelot
- JWT authentication and token issuance
- A minimal Identity service endpoint 
- A Weather service using Redis for distributed caching
- Shared library for common types


## Projects
- AuthenticationApi — JWT endpoints (register/login). In-memory store used for demo purposes.
- Identity — Minimal API endpoint: GET `/api/user`.
- Weather — Weather forecast API with Redis-backed distributed cache.
- Gateway — Ocelot API Gateway for centralized routing, rate limiting and middleware.
- SharedLibrary — shared types and utilities.

## Tech stack
- .NET 8 (C# 12)
- ASP.NET Core (Controllers + Minimal APIs)
- Ocelot (API Gateway)
- JWT authentication (Microsoft.AspNetCore.Authentication.JwtBearer)
- Redis caching via Microsoft.Extensions.Caching.StackExchangeRedis
- Swagger / OpenAPI (Swashbuckle)

## Prerequisites
- .NET 8 SDK
- Redis for Weather service (optional for caching; Docker recommended)
  - Example: `docker run -p 6379:6379 redis`
- Git

## Quick start (local)
1. Clone repository
   - git clone https://github.com/PritamBarua99/APIGatewayMicroservice
2. Build
   - dotnet build
3. Run services (recommended separate terminals)
   - Identity: dotnet run --project Identity
   - AuthenticationApi: dotnet run --project AuthenticationApi
   - Weather: dotnet run --project Weather
   - Gateway: dotnet run --project Gateway

Adjust ports via launchSettings or pass --urls if needed.

## Configuration
Add environment variables or appsettings.json entries for each service as required.

Example `appsettings.json` (AuthenticationApi needs JWT values; Weather needs Redis address if not using default localhost):

{
  "Authentication": {
    "Key": "change-this-to-a-secure-key",
    "Issuer": "my-issuer",
    "Audience": "my-audience"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}

Notes:
- AuthenticationApi expects `Authentication:Key`, `Authentication:Issuer`, and `Authentication:Audience`.
- Weather defaults to Redis at `localhost:6379` in code; change if different.

## Important endpoints
- Identity
  - GET /api/user — returns sample user list (minimal API)
- AuthenticationApi
  - POST /Account/register/{email}/{password} — register (demo, in-memory)
  - POST /Account/login/{email}/{password} — login (returns JWT)
- Weather
  - GET /api/WeatherForecast — weather data cached in Redis
- Gateway
  - Routes are defined in `Gateway/ocelot.json` — gateway proxies to services

## Swagger
Each service exposes Swagger UI in Development environment. Run the service and open `http://<host>:<port>/swagger`.

## Screenshot
<img width="2560" height="1440" alt="image" src="https://github.com/user-attachments/assets/035928e5-8b78-41e8-bf99-d02e6bd58306" />

## Contact Me
Impressed :) Reach out to me on my email: pritambarua99@gmail.com
