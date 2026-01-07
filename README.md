# CompanyEmployeeManagement

A sample company & employee management backend built with ASP.NET Core.  
This repository demonstrates a layered clean architecture with Repository, Service, and Presentation layers, plus logging and shared utilities.

## Features
- Clean layered architecture: Contracts → Repository → Service → Presentation
- Role-based authentication (JWT)
- CRUD endpoints for companies and employees
- Centralized logging via LoggerService
- DTO mapping and validation patterns (AutoMapper / FluentValidation recommended if used)

## Tech Stack
- .NET (ASP.NET Core)
- C#
- Entity Framework Core (SQL Server)
- GitHub / Git
- xUnit, Moq for testing (recommended)

## Architecture
- CompanyEmployees.Presentation — ASP.NET Core Web API project (entry point)
- Service / Service.Contracts — Business logic layer and interfaces
- Repository — Data access implementations
- Entities — Domain entities / models
- Contracts — DTOs and request/response contracts
- LoggerService — Centralized logging utility
- Shared — Common utilities/helpers

The API implements a Repository-Service pattern to keep business logic separate from data access.

## Prerequisites
- .NET SDK 7.x (or the version used by the project)
- SQL Server (local or remote), or use Docker SQL image
- (Optional) dotnet-ef for migrations:
  dotnet tool install --global dotnet-ef

## Getting started (local development)
1. Clone the repository
   git clone https://github.com/Mhammed90/CompanyEmployeeManagement.git
2. Open the solution:
   - Visual Studio: open CompanyEmployees.sln
   - VS Code: open folder and use the C# extension
3. Configure your appsettings (see below)
4. Restore packages and build:
   dotnet restore
   dotnet build
5. Apply database migrations (if using EF Core migrations):
   dotnet ef database update --project Repository --startup-project CompanyEmployees.Presentation
6. Run the API:
   dotnet run --project CompanyEmployees.Presentation




## API usage & example endpoints

Common endpoints (replace with actual endpoints in code):
- POST /api/auth/login — obtain JWT token
- POST /api/auth/register — create user (if supported)
- GET /api/companies — list companies
- GET /api/companies/{id} — get company details
- POST /api/companies — create company
- GET /api/employees — list employees
- GET /api/employees/{id} — get employee details
- POST /api/employees — create employee


## Contributing
1. Fork the repository
2. Create a feature branch: git checkout -b feat/my-feature
3. Commit your changes and push
4. Open a PR with description and testing steps

