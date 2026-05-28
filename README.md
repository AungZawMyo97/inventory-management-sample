# Mini Mart Inventory Management System

Mini Mart Inventory Management System is an ASP.NET Core MVC application for managing a small retail store inventory workflow. It provides screens for dashboard monitoring, product catalog setup, stock adjustments, supplier registration, and point-of-sale checkout.

The solution is organized around Clean Architecture principles so business-facing code can evolve separately from the MVC presentation layer and infrastructure concerns.

## Features

- Dashboard overview with inventory value, product count, low-stock alerts, and today's sales.
- Product catalog management with SKU preview and product creation.
- Inventory movement tracking for opening stock, manual adjustments, and POS sales.
- Supplier registration for category and contact tracking.
- Checkout flow that calculates subtotal, tax, and total, then deducts sold quantities from inventory.
- In-memory demo data store for quick local development without a database setup.

## Architecture

The project follows a layered structure:

```text
src/
  MiniMart.Domain/          Core domain layer
  MiniMart.Application/     Application contracts, DTOs, and use-case interfaces
  MiniMart.Infrastructure/  Infrastructure implementations and dependency injection
  MiniMart.Web/             ASP.NET Core MVC controllers, views, and static assets
```

Layer responsibilities:

- `MiniMart.Domain`: Holds core business concepts and domain rules. This layer should not depend on ASP.NET Core, Entity Framework, or infrastructure packages.
- `MiniMart.Application`: Defines application-facing abstractions, DTOs, and service contracts.
- `MiniMart.Infrastructure`: Implements application contracts. The current implementation uses `InMemoryDemoInventoryStore` for demo inventory state.
- `MiniMart.Web`: Contains MVC controllers, Razor views, app startup, and web assets. It uses dependency injection instead of directly creating services.

The main application agents are:

- Catalog Agent: product metadata, categories, SKUs, and pricing.
- Inventory Agent: stock quantities, adjustments, movements, and low-stock visibility.
- Procurement Agent: supplier information and inbound stock workflow direction.
- POS Agent: checkout, tax calculation, sale completion, and inventory deduction.

## Prerequisites

- .NET SDK compatible with `net10.0`.
- Git, if you are cloning the repository.
- A terminal such as PowerShell, Windows Terminal, or the Visual Studio Developer PowerShell.

Check your installed SDKs:

```powershell
dotnet --list-sdks
```

## Installation

1. Clone the repository:

```powershell
git clone <repository-url>
cd inventory-management-c-sharp
```

2. Restore NuGet packages:

```powershell
dotnet restore MiniMartInventory.slnx
```

3. Build the solution:

```powershell
dotnet build MiniMartInventory.slnx
```

4. Run the MVC web application:

```powershell
dotnet run --project src\MiniMart.Web\MiniMart.Web.csproj
```

5. Open the app in a browser:

```text
http://localhost:5229
```

The HTTPS launch profile is also configured for:

```text
https://localhost:7029
```

## Running from Visual Studio

1. Open `MiniMartInventory.slnx`.
2. Set `MiniMart.Web` as the startup project.
3. Select the `http` or `https` launch profile.
4. Press `F5` to debug or `Ctrl+F5` to run without debugging.

## Current Data Storage

The application currently uses an in-memory demo store registered through dependency injection:

```csharp
services.AddSingleton<IDemoInventoryStore, InMemoryDemoInventoryStore>();
```

This means data is reset when the application process restarts. No database, connection string, or migration step is required for the current version.

## Useful Commands

Restore dependencies:

```powershell
dotnet restore MiniMartInventory.slnx
```

Build:

```powershell
dotnet build MiniMartInventory.slnx
```

Run:

```powershell
dotnet run --project src\MiniMart.Web\MiniMart.Web.csproj
```

Clean build outputs:

```powershell
dotnet clean MiniMartInventory.slnx
```

## Development Notes

- Keep controllers focused on HTTP concerns and delegate business behavior to application services.
- Add new use cases through application interfaces before implementing infrastructure details.
- Keep the web layer dependent on abstractions and dependency injection.
- Replace the in-memory store with a repository-backed implementation when persistent storage is introduced.
- Add tests as business rules move out of demo workflows and into stable application services.

## Project Status

This is a working MVC demo foundation for a Mini Mart inventory system. The current implementation is suitable for local demonstration and UI workflow development. Persistence, authentication, reporting, and richer domain services can be added incrementally within the existing layered structure.
