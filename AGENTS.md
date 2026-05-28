\# AGENTS.md: Mini Mart Inventory Management System



\## System Overview

This document defines the functional agents (Application Services and Domain Handlers) for the Mini Mart Inventory Management System. The project is built using \*\*.NET MVC\*\*, adhering to \*\*Clean Architecture\*\* and \*\*SOLID\*\* principles to ensure the codebase is maintainable, scalable, and testable.



\---



\## Architectural Foundation (Clean Architecture)

To ensure the agents operate independently of the UI and Database, the system is divided into four distinct layers:



1\. \*\*Domain Layer (Core):\*\* Contains Enterprise logic, Entities (e.g., `Product`, `StockMovement`), and core business rules. (Zero external dependencies).

2\. \*\*Application Layer (The Agents):\*\* Contains business Use Cases, Interfaces (e.g., `IProductService`, `IInventoryRepository`), and DTOs.

3\. \*\*Infrastructure Layer:\*\* Implements the interfaces defined in the Application layer (e.g., Entity Framework Core `DbContext`, File Logging, third-party integrations).

4\. \*\*Web Layer (.NET MVC):\*\* The Presentation layer containing Controllers, Views, and ViewModels. Depends \*only\* on the Application layer via Dependency Injection.



\---



\## The Agents (Core Application Services)



\### 1. Catalog Agent (`ProductManagementService`)

\*\*Role:\*\* Manages the master data of items sold in the Mini Mart.

\*\*Responsibilities:\*\*

\* Handles creation, updates, and categorization of Products.

\* Manages Barcodes/SKUs and pricing.

\* \*\*SOLID Application:\*\* \* \*Single Responsibility Principle (SRP):\* This agent only cares about product metadata, not how much stock is in the backroom.



\### 2. Inventory Agent (`StockMovementService`)

\*\*Role:\*\* The gatekeeper of stock quantities.

\*\*Responsibilities:\*\*

\* Processes internal stock adjustments (e.g., damages, expiry).

\* Validates stock availability before sales.

\* Triggers "Low Stock" domain events.

\* \*\*SOLID Application:\*\*

&#x20; \* \*Open/Closed Principle (OCP):\* Uses abstract `StockAdjustmentStrategy`. We can add new adjustment types (e.g., `TheftAdjustment`, `ExpiryAdjustment`) without modifying the core inventory calculation logic.



\### 3. Procurement Agent (`SupplierManagementService`)

\*\*Role:\*\* Manages inbound stock and supplier relationships.

\*\*Responsibilities:\*\*

\* Registers new suppliers.

\* Generates Purchase Orders (POs) and processes Goods Received Notes (GRNs).

\* Interacts with the Inventory Agent to increment stock upon receiving deliveries.



\### 4. Point of Sale (POS) Agent (`CheckoutService`)

\*\*Role:\*\* Manages the outward flow of inventory to customers.

\*\*Responsibilities:\*\*

\* Calculates cart totals, applies taxes, and handles checkout logic.

\* Dispatches a `SaleCompletedEvent`. (The Inventory Agent listens to this event to deduct stock, keeping the POS Agent decoupled from direct database inventory tables).

\* \*\*SOLID Application:\*\*

&#x20; \* \*Interface Segregation Principle (ISP):\* The POS Agent depends on a lean `IStockDeductor` interface rather than a massive `IInventoryManager` interface that includes functions it doesn't need (like ordering from suppliers).



\---



\## Implementation of SOLID Principles



\### 1. Single Responsibility Principle (SRP)

Each Agent/Service has exactly one reason to change. 

\* \*Example:\* The `ReportController` in the MVC layer only handles HTTP requests and returning Views. It delegates the actual data aggregation to an `IReportingService`. 



\### 2. Open/Closed Principle (OCP)

The system is open for extension but closed for modification.

\* \*Example:\* Discount calculations are implemented using an `IDiscountPolicy` interface. If the Mini Mart wants to add a "Buy One Get One Free" promotion, we create a new class implementing `IDiscountPolicy` without touching the existing `CheckoutService` code.



\### 3. Liskov Substitution Principle (LSP)

Derived classes must be substitutable for their base classes.

\* \*Example:\* Our Infrastructure layer uses `SqlProductRepository` which implements `IProductRepository`. If we later decide to use a different database (e.g., PostgreSQL), we can swap in `PgSqlProductRepository` without breaking the Application Layer.



\### 4. Interface Segregation Principle (ISP)

Clients should not be forced to depend on interfaces they do not use.

\* \*Example:\* Instead of a monolithic `IRepository`, we use focused interfaces: `IProductReadRepository`, `IProductWriteRepository`. A view-only MVC Controller will only inject `IProductReadRepository`.



\### 5. Dependency Inversion Principle (DIP)

High-level modules must not depend on low-level modules. Both should depend on abstractions.

\* \*Example:\* The .NET MVC Controllers NEVER instantiate services directly using the `new` keyword. Instead, they accept interfaces via constructor injection:

```csharp

public class InventoryController : Controller 

{

&#x20;   private readonly IStockMovementService \_stockService;



&#x20;   // Injected by ASP.NET Core DI Container

&#x20;   public InventoryController(IStockMovementService stockService) 

&#x20;   {

&#x20;       \_stockService = stockService;

&#x20;   }

}

