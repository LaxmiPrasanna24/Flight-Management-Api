# Flight Management API

## Project Overview

Flight Management API is a backend application developed using ASP.NET Core Web API and Entity Framework Core. The system allows management of flight information through RESTful APIs. It supports creating, retrieving, updating, deleting, filtering, sorting, and paginating flight records.
The project also integrates .NET Aspire for application orchestration, health monitoring, and observability.

---

## Technologies Used

### Backend

* ASP.NET Core 8 Web API
* C#

### Database

* SQL Server Express
* Entity Framework Core

### API Documentation

* Swagger 

### Validation

* FluentValidation

### Monitoring

* .NET Aspire Dashboard
* Health Checks

### Development Tools

* Visual Studio Code
* Git & GitHub
* Postman

---

## Architecture

This application follows a layered architecture:

```text
Client
   │
   ▼
Controller Layer
   │
   ▼
Service Layer
   │
   ▼
Repository Layer
   │
   ▼
Entity Framework Core
   │
   ▼
SQL Server Database
```

### Controller Layer

Handles incoming HTTP requests and returns responses.

### Service Layer

Contains business logic and validation processing.

### Repository Layer

Handles database operations and data access.

### Database Layer

Stores flight information using SQL Server.

---

## Folder Structure

```text
FlightManagementSystem
│
├── FlightManagement.Api
│   │
│   ├── Controllers
│   │   └── FlightsController.cs
│   │
│   ├── Services
│   │   ├── IFlightService.cs
│   │   └── FlightService.cs
│   │
│   ├── Repositories
│   │   ├── IFlightRepository.cs
│   │   └── FlightRepository.cs
│   │
│   ├── Models
│   │   └── Flight.cs
│   │
│   ├── DTOs
│   │   ├── ApiResponse.cs
│   │   ├── PagedResult.cs
│   │   └── FlightQueryParameters.cs
│   │
│   ├── Validators
│   │   └── FlightValidator.cs
│   │
│   ├── Data
│   │   └── AppDbContext.cs
│   │
│   ├── Middlewares
│   │   └── ExceptionMiddleware.cs
│   │
│   ├── Program.cs
│   └── appsettings.json
│
├── FlightManagement.AppHost
│   └── Program.cs
│
└── FlightManagementSystem.sln
```

---

## Setup Instructions

### Clone Repository

```bash
git clone <repository-url>
cd FlightManagementSystem
```

### Restore Packages

```bash
dotnet restore
```

### Build Solution

```bash
dotnet build
```

### Run API

```bash
dotnet run --project FlightManagement.Api
```

### Run Aspire AppHost

```bash
dotnet run --project FlightManagement.AppHost
```

---

## Database Setup

### Create Migration

```bash
dotnet ef migrations add InitialCreate
```

### Apply Migration

```bash
dotnet ef database update
```

### Connection String

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=FlightManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## Swagger URL

After running the API:

```text
https://localhost:5256/swagger
```

Swagger provides interactive documentation and API testing capabilities.

---

## Aspire Dashboard URL

After running AppHost:

```text
https://localhost:17050/login?t=242ff6faf6482ddcf8a9c4e970c48ece
```

The dashboard provides:

* Application monitoring
* Logs
* Traces
* Metrics
* Health status
* Resource management

---

## API Endpoints

### Get All Flights

```http
GET /api/flights
```

Supports:

* Pagination
* Filtering
* Sorting

### Get Flight By Id

```http
GET /api/flights/{id}
```

### Create Flight

```http
POST /api/flights
```

### Update Flight

```http
PUT /api/flights/{id}
```

### Delete Flight

```http
DELETE /api/flights/{id}
```

### Health Check

```http
GET /health
```

---

## Features Implemented

* CRUD Operations
* Entity Framework Core
* SQL Server Integration
* Repository Pattern
* Service Layer Pattern
* DTOs
* FluentValidation
* Global Exception Handling Middleware
* Pagination
* Filtering
* Sorting
* Swagger Documentation
* Aspire Dashboard Integration
* Health Checks
* Logging and Monitoring
