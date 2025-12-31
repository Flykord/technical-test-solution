# Implementation

This document should describe how to run the solution locally. It is not intended for production deployment.

## Environment Requirements

> List the OS, SDK version, tools, and anything else needed to build and run the solution.
> 
> Example:
> - Windows 10 or newer
> - .NET 8.0 SDK
> - Visual Studio 2022 or higher

...

## Project Structure

> Describe what each top-level folder contains and how they relate to each other.
> 
> Example:
> - `api/`: Contains the Web API backend
> - `ui/`: WPF desktop application
> - `database/`: Scripts for schema creation

...

## API Setup

> Indicate how to build and run the API, including commands and required configurations.
> 
> Example:
> ```bash
> cd api
> dotnet restore
> dotnet run
> ```

...

## Database Setup
> Open SQL Server Management Studio (SSMS).
> Connect to your local SQL Server instance (example):
> JQMX-NB263\SQLEXPRESS
> Create a database named:
> TechnicalTestDB
> Ensure your Windows user has access to the database:
> The application uses Windows Authentication.
> Your user must have at least db_owner or db_datareader/db_datawriter permissions.
> Note: The database schema is created automatically by Entity Framework when the application runs for the first time (Code First approach).

## UI Setup

> UI Setup (WPF Application)
> Open the solution in Visual Studio 2022.
> Set the WPF project as Startup Project.
> Restore NuGet packages (automatic or via dotnet restore).
> Run the application using:
> F5 (Debug) or Ctrl + F5 (Without Debugging)
> The UI connects directly to the database using Entity Framework Core


## Configuration

> Key configuration files:
> `appsettings.json`:
> - Database connection string
> - Logging configuration
> Example connection string:
> - "ConnectionStrings": {
  "DefaultConnection": "Server=JQMX-NB263\\SQLEXPRESS;Database=TechnicalTestDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
> `log4net.config.xml`:
> - Controls logging behavior and file output

## Notes & Assumptions

> This implementation is focused on clarity, correctness, and maintainability, not production hardening.
> No installer is provided; the application is run directly from Visual Studio.
> Error handling is implemented at ViewModel and repository levels.
> The WPF application follows the MVVM pattern.
> Database access is performed using Entity Framework Core with repositories.
> Paging and filtering logic is handled in the ViewModel layer.
> Transient SQL errors may occur if SQL Server is not running.

## Known Limitations
> No authentication/authorization layer.
> No background workers or retry policies enabled for SQL Server.