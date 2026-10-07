# EcommerceCore

A modular-monolith e-commerce backend with an Angular front end. I built it to explore how far you can push module boundaries inside a single deployable before you need microservices.

## What it is
One ASP.NET Core application split into three modules (bounded contexts):
- **Catalog:** product inventory in SQL Server.
- **Basket:** short-lived cart state in Redis.
- **Orders:** the checkout and order domain.

## Rules I set for myself
1. **Separate schemas.** Each module has its own `DbContext`. Catalog can't query the Orders tables.
2. **CQRS with MediatR.** Reads and writes go through separate MediatR requests.
3. **Validation in the pipeline.** FluentValidation runs as a MediatR pipeline behavior before any handler logic.
4. **Lazy-loaded front-end features.** The Angular shell lazy-loads `/catalog`, `/basket` and `/orders`, mirroring the backend modules.

## How modules talk
Modules never call each other's services directly. They communicate through in-process integration events (MediatR notifications) defined in a shared kernel.

Checkout flow:
1. The UI submits checkout.
2. Orders handles `CheckoutCommand` and saves the order in its own schema.
3. Orders publishes `OrderCreatedIntegrationEvent`.
4. A Basket handler picks it up and clears the cart in Redis, without knowing anything about the Orders internals.

## Stack
.NET 9 · ASP.NET Core Web API · EF Core · SQL Server · StackExchange.Redis · MediatR · FluentValidation · Angular 18 (standalone) · RxJS · Tailwind CSS

## Run it locally
You need the .NET 9 SDK, Node.js with the Angular CLI, SQL Server, and Redis (Docker is easiest: `docker run -d -p 6379:6379 redis`).
1. Point the connection strings in `src/EcommerceCore.API/appsettings.Development.json` at your SQL Server and Redis.
2. Apply migrations and run the API: `cd src/EcommerceCore.API && dotnet ef database update && dotnet run` (each module's `DbContext` may need its own `--context` migration step).
3. Run the UI: `cd ui && npm install && ng serve`, then open `http://localhost:4200`.

## Decisions and known gaps
| Area | Decision | Gap / next step |
| :--- | :--- | :--- |
| Validation | `ValidationBehavior` in the MediatR pipeline | Needs global exception middleware that maps `ValidationException` to 400 |
| Basket pricing | `UpdateBasketCommand` accepts unit prices from the client | **Security gap:** Orders should re-check prices against Catalog at checkout |
| Front-end state | RxJS `BehaviorSubject` for the cart | Planned move to Angular Signals |
| Auth | Development CORS policy, hardcoded `buyerId` | Add an identity provider (e.g. Keycloak or Duende) and JWT bearer tokens |

---

Built by Jovan Madzic, Software Engineer in Belgrade · [LinkedIn](https://www.linkedin.com/in/jovan-madzic-12093b202/) · [GitHub](https://github.com/ckejoM)
