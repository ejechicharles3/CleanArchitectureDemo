\# CleanArchitectureDemo



A .NET 10 Web API demonstrating Clean Architecture principles and commonly used software design patterns in enterprise application development.



\## Overview



CleanArchitectureDemo is a learning and portfolio project built to demonstrate how to structure a maintainable, testable, and extensible .NET application using Clean Architecture.



The application currently focuses on member management and demonstrates separation of concerns across the Domain, Application, Infrastructure, and API layers.



\## Architecture



The solution is organized into the following projects:





CleanArchitectureDemo

│

├── src

│   ├── CleanArchitectureDemo.Domain

│   │

│   ├── CleanArchitectureDemo.Application

│   │

│   ├── CleanArchitectureDemo.Infrastructure

│   │

│   ├── CleanArchitectureDemo.API

│   │

│   └── CleanArchitectureDemo.Shared

│

└── CleanArchitectureDemo.Tests





\### Layer responsibilities



\*\*Domain\*\*

\- Contains core domain entities.

\- Defines business data and domain behavior.

\- Has no dependency on other application layers.



\*\*Application\*\*

\- Contains application services and interfaces.

\- Defines repository and Unit of Work abstractions.

\- Handles application use cases and DTO mapping.

\- Depends on the Domain layer.



\*\*Infrastructure\*\*

\- Implements repository and Unit of Work abstractions.

\- Handles Entity Framework Core and database persistence.

\- Contains database configurations and migrations.

\- Depends on Application and Domain.



\*\*API\*\*

\- Provides the application entry point.

\- Configures dependency injection.

\- Connects the Application and Infrastructure layers.



\*\*Tests\*\*

\- Contains unit tests for application services.

\- Uses xUnit and Moq.



\## Design Patterns and Principles



\- Clean Architecture

\- Repository Pattern

\- Unit of Work Pattern

\- Dependency Injection

\- Separation of Concerns

\- SOLID Principles



\## Technologies



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- Entity Framework Core

\- Microsoft SQL Server

\- xUnit

\- Moq

\- Git and GitHub

\- Docker



\## Getting Started



\### Prerequisites



\- .NET 10 SDK

\- Microsoft SQL Server or SQL Server LocalDB

\- Visual Studio 2026 or a compatible .NET development environment



\### Clone the repository





git clone https://github.com/ejechicharles3/CleanArchitectureDemo.git





Navigate to the project directory:





cd CleanArchitectureDemo





\### Configure the database



Update the connection string in:



`src/CleanArchitectureDemo.API/appsettings.json`



The default configuration uses SQL Server LocalDB:





{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Server=(localdb)\\\\MSSQLLocalDB;Database=CleanArchitectureDemoDb;Trusted\_Connection=True;TrustServerCertificate=True;"

&#x20; }

}





Change the connection string if you are using another SQL Server instance.



\### Apply database migrations



Using Visual Studio Package Manager Console:





Update-Database -Project CleanArchitectureDemo.Infrastructure -StartupProject CleanArchitectureDemo.API -Context AppDbContext





\### Build the solution





dotnet build





\### Run the API





dotnet run --project src/CleanArchitectureDemo.API





\### Run unit tests





dotnet test





\## Testing



The project uses:



\- \*\*xUnit\*\* for unit testing.

\- \*\*Moq\*\* for mocking dependencies.



The current test suite includes a unit test for the member creation application service.



\## Repository



\[GitHub - CleanArchitectureDemo](https://github.com/ejechicharles3/CleanArchitectureDemo)



\## Author



\*\*Charles Ejechi\*\*



Senior .NET Software Engineer

