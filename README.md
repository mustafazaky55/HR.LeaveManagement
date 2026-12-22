# HR Leave Management

A leave management REST API built with ASP.NET Core using Clean Architecture.

## Tech stack

- .NET [version]
- ASP.NET Core Web API
- Entity Framework Core with SQL Server
- MediatR (CQRS: commands and queries)
- AutoMapper
- FluentValidation

## Project structure

```
src/
├── api/             HR.LeaveManagement.Api              (controllers, Program.cs)
├── core/
│   ├── HR.LeaveManagement.Application                   (handlers, DTOs, validators, contracts)
│   └── HR.LeaveManagment.Domain                         (entities)
└── infrastructure/
    ├── HR.LeaveManagement.Infrastructure                (email, logging)
    └── HR.LeaveManagement.Persistence                   (DbContext, repositories, migrations)
```

Dependencies point inward: Api and Infrastructure depend on Application, and Application depends on Domain.

## Getting started

### Prerequisites

- .NET SDK [version]
- SQL Server (LocalDB or full instance)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR-USERNAME/HR.LeaveManagement.Clean.git
   cd HR.LeaveManagement.Clean
   ```
2. Copy `appsettings.example.json` to `appsettings.json` in the Api project and set your connection string.
3. Create the database:
   ```bash
   dotnet ef database update --project src/infrastructure/HR.LeaveManagement.Persistence --startup-project src/api/HR.LeaveManagement.Api
   ```
4. Run the API:
   ```bash
   dotnet run --project src/api/HR.LeaveManagement.Api
   ```
5. Open Swagger at `https://localhost:[port]/swagger`.

## Features

- Leave types: create, read, update, delete
- [Leave allocations]
- [Leave requests]

## Status

Work in progress, built while following a Clean Architecture course.