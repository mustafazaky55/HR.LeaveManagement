# HR Leave Management

A leave management REST API built with ASP.NET Core using Clean Architecture and CQRS.

## Tech stack

- .NET [version]
- ASP.NET Core Web API
- Entity Framework Core with SQL Server
- MediatR (CQRS: commands and queries)
- AutoMapper
- FluentValidation

## Project structure

```
HR.LeaveManagement.Api              Controllers, Program.cs
HR.LeaveManagement.Application      Handlers, DTOs, validators, contracts, mapping
HR.LeaveManagment.Domain            Entities
HR.LeaveManagement.Infrastructure   Email and logging services
HR.LeaveManagement.Persistence      DbContext, repositories, configurations, migrations
```

Dependencies point inward: Api, Infrastructure, and Persistence depend on Application, and Application depends on Domain.

## Getting started

### Prerequisites

- .NET SDK [version]
- SQL Server (LocalDB or a full instance)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/mustafazaky55/HR.LeaveManagement.Clean.git
   cd HR.LeaveManagement.Clean
   ```

2. Create `appsettings.json` in the `HR.LeaveManagement.Api` folder (it is not stored in the repo) and set your connection string:
   ```json
   {
     "ConnectionStrings": {
       "HrDatabaseConnectionString": "Server=.;Database=HrLeaveManagement;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "Logging": {
       "LogLevel": { "Default": "Information" }
     },
     "AllowedHosts": "*"
   }
   ```

3. Create the database:
   ```bash
   dotnet ef database update --project HR.LeaveManagement.Persistence --startup-project HR.LeaveManagement.Api
   ```

4. Run the API:
   ```bash
   dotnet run --project HR.LeaveManagement.Api
   ```

5. Open Swagger at `https://localhost:[port]/swagger`.

## Features

- Leave types: create, read, update, delete
- [Leave allocations]
- [Leave requests]
