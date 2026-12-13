# Store Management System (ASP.NET Core MVC)

## Requirements
- .NET SDK matching the target framework in `project.csproj`
- SQL Server / SQL Server Express
- Visual Studio or VS Code

## Clone and run
```bash
git clone -b mvc-conversion https://github.com/Ibrahim-Mahmoudd/opp_project.git
cd opp_project
dotnet restore
dotnet run
```

Open the project folder in Visual Studio and run the `project` startup project.

## Database
This project uses Database First and expects the existing SQL Server database. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your local SQL Server instance and database before running. Never commit personal or production credentials.

## Architecture
- Models: database entities
- Data: Entity Framework Core DbContext
- Services/Interface: service contracts
- Services/Implementation: business logic
- Controllers: MVC request handling
- Views: Razor pages
