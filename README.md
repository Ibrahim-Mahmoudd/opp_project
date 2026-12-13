# Store Management System — ASP.NET Core MVC

A Database-First ASP.NET Core MVC application using C#, Entity Framework Core and SQL Server.

## Requirements
- .NET 10 SDK
- SQL Server (SQL Server Express is supported)
- Visual Studio 2026 or VS Code (optional)

## Clone this MVC version
```bash
git clone -b mvc-conversion https://github.com/Ibrahim-Mahmoudd/opp_project.git
cd opp_project
```

## Configure SQL Server
Open `appsettings.json` and change `ConnectionStrings:DefaultConnection` to match your SQL Server instance and the database that contains the existing POS tables.

Example for SQL Server Express:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=store;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Do not run migrations against your existing database unless you intentionally want to change its schema. This project follows Database First.

## Restore and run
```bash
dotnet restore
dotnet build
dotnet run
```
Open the HTTPS/HTTP URL printed by the .NET CLI.

## MVC modules
Dashboard, Branches, Categories, Products, Customers, Suppliers, Users, Roles, Purchases, Sales, Inventory, Inventory Transactions, Stock Transfers and Payments.

## Important database note
The database is expected to exist already. Primary keys are configured as `ValueGeneratedNever` in the scaffolded model, so enter unique IDs when creating records unless your actual SQL Server schema uses identity columns. The model and database schema must match.
