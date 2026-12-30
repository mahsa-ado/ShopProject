# ShopProject

ShopProject is a layered e-commerce Web API built with ASP.NET Core. It provides account authentication, product and category management, shopping carts, checkout, orders, and payment-status workflows backed by SQL Server.

## Features

- User registration and login with JWT bearer authentication
- Role-based access for administrators and customers
- Product and product-category management
- Shopping-cart creation and cart-item management with ownership checks
- Checkout that validates stock, calculates the order total, creates order items, and updates inventory
- Payment records with pending, paid, and failed states
- Order status workflow: `Pending` -> `Processing` -> `Shipped` -> `Delivered`
- DTO-based request and response models
- Entity Framework Core persistence, SQL Server support, and migrations
- Development OpenAPI document

## Architecture

The solution separates HTTP handling, application logic, domain models, and database access into four projects:

| Project | Responsibility |
| --- | --- |
| `ShopProject` | ASP.NET Core API, controllers, authentication setup, and application startup |
| `ShopProject.Application` | Services, DTOs, and application contracts |
| `ShopProject.Domain` | Entities, enums, repository contracts, and domain service contracts |
| `ShopProject.Infrastructure` | EF Core `DbContext`, SQL Server configurations, repositories, migrations, and data seeding |

Controllers translate HTTP requests into service calls. Services contain application rules, validation, and authorization checks. Repositories handle persistence through Entity Framework Core.

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server
- JWT bearer authentication
- ASP.NET Core Identity password hashing
- OpenAPI

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB, Developer Edition, or another SQL Server instance)
- Git

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/mahsa-ado/ShopProject.git
cd ShopProject
```

### 2. Configure local secrets

The API reads its database connection string and JWT settings from configuration. Keep real connection strings and signing keys out of source control. Configure them with .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ShopProjectDb;Trusted_Connection=True;TrustServerCertificate=True" --project ShopProject/ShopProject.Api.csproj
dotnet user-secrets set "Jwt:SecretKey" "replace-with-a-long-random-secret-key-of-at-least-32-bytes" --project ShopProject/ShopProject.Api.csproj
dotnet user-secrets set "Jwt:Issuer" "ShopProject" --project ShopProject/ShopProject.Api.csproj
dotnet user-secrets set "Jwt:Audience" "ShopProjectClients" --project ShopProject/ShopProject.Api.csproj
```

Use values that match your SQL Server installation. For production, provide these settings through the deployment environment's secret-management system.

### 3. Restore and run

```bash
dotnet restore
dotnet run --project ShopProject/ShopProject.Api.csproj
```

With the included launch settings, the API uses `https://localhost:7124` and `http://localhost:5279`. On startup, the application applies existing EF Core migrations and runs the development data seeder.

In the Development environment, the OpenAPI document is available at:

```text
https://localhost:7124/openapi/v1.json
```

The project maps an OpenAPI document; a Swagger UI page is not currently configured.

## API Overview

All routes use the `/api` prefix. Protected endpoints require a bearer token in the `Authorization` header:

```http
Authorization: Bearer <access-token>
```

| Area | Example routes | Access |
| --- | --- | --- |
| Users | `POST /api/User`, `POST /api/User/login` | Registration and login are anonymous; other operations require authentication, with some limited to admins |
| Products | `GET /api/Product`, `GET /api/Product/{id}`, `POST /api/Product`, `PUT /api/Product/{id}`, `DELETE /api/Product/{id}` | Reads are public; changes are admin-only |
| Categories | `GET /api/ProductCategory`, `GET /api/ProductCategory/{id}`, `POST /api/ProductCategory`, `PUT /api/ProductCategory/{id}`, `DELETE /api/ProductCategory/{id}` | Reads are public; changes are admin-only |
| Shopping carts | `POST /api/ShoppingCart`, `GET /api/ShoppingCart/{id}`, `DELETE /api/ShoppingCart/{id}` | Authenticated users; service-level ownership checks apply |
| Cart items | `POST /api/CartItem`, `GET /api/CartItem/{id}`, `GET /api/CartItem/cart/{cartId}`, `PUT /api/CartItem/{id}`, `DELETE /api/CartItem/{id}` | Authenticated users; cart ownership is checked by services |
| Orders | `POST /api/Order`, `GET /api/Order/{id}`, `GET /api/Order/user/{userId}`, `PUT /api/Order/{id}`, `DELETE /api/Order/{id}` | Authenticated; owner/admin checks apply, and order administration is restricted |
| Payments | `POST /api/Payment`, `GET /api/Payment/{id}`, `GET /api/Payment/user/{userId}`, `PUT /api/Payment/{id}` | Authenticated; payment status changes are admin-only |
| Order items | `GET /api/OrderItem/{id}`, `GET /api/OrderItem/order/{orderId}` | Authenticated; access is checked in the application service |

Request bodies are defined by the DTOs under `ShopProject.Application/Dtos`.

## Order and Payment Flow

1. A customer adds products to their shopping cart.
2. Checkout creates a `Pending` order, records its order items, checks stock, decreases inventory, and clears the cart items.
3. The customer creates a payment for the pending order. The payment starts as `Pending`.
4. An administrator records the payment outcome. A successful payment changes the order to `Processing`.
5. An administrator can then move the order from `Processing` to `Shipped`, and from `Shipped` to `Delivered`.

A pending order can also be cancelled through the delete-order endpoint when it has no pending or successful payment. The service restores the reserved product stock.

The payment workflow is a project-level status flow; it does not integrate with an external payment gateway.

## Database Migrations

Migrations are stored in `ShopProject.Infrastructure`. The API applies existing migrations during startup. To create a migration from the repository root using the Package Manager Console:

```powershell
Add-Migration MigrationName -Project ShopProject.Infrastructure -StartupProject ShopProject.Api
```

Or with the .NET CLI:

```bash
dotnet ef migrations add MigrationName --project ShopProject.Infrastructure/ShopProject.Infrastructure.csproj --startup-project ShopProject/ShopProject.Api.csproj
```

## Security Notes

- Do not commit real JWT signing keys or database credentials.
- The current development data seeder contains a predefined admin account. Review and replace its development credentials before sharing the application or deploying it; do not use development seed credentials in production.
- Use HTTPS and production-grade secret storage when deploying.

## Project Status

This repository is an educational e-commerce backend project. It is intended for learning and demonstration and does not include a production payment-provider integration or a frontend client.
