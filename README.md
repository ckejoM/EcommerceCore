> Created by Jovan Madzic | Software Engineer, https://www.linkedin.com/in/jovan-madzic-12093b202/

# Distributed E-Commerce Core

A production-grade Modular Monolith demonstrating advanced .NET backend architecture and a reactive Angular micro-frontend shell. This project prioritizes strict boundary enforcement, Domain-Driven Design (DDD), and event-driven decoupling over feature bloat.

## 🏗️ Architecture Overview

Unlike traditional N-Tier applications, this system is divided into vertical feature slices (Bounded Contexts):

* **Catalog Module:** Durable SQL-backed product inventory.
* **Basket Module:** High-performance, highly concurrent Redis cache for temporary cart state.
* **Orders Module:** Transactional checkout domain.

### 🛡️ Engineering Standards Enforced:
1. **Strict Schema Isolation:** Modules do not share a `DbContext`. The Catalog module cannot query the Orders tables, preventing database-level coupling.
2. **CQRS:** Read and write operations are strictly separated using MediatR pipelines.
3. **Automated Validation:** `FluentValidation` runs automatically as a MediatR pipeline behavior before any domain logic is executed.
4. **Micro-Frontend Routing:** The Angular shell lazy-loads feature modules (`/catalog`, `/basket`, `/orders`) to maintain boundary isolation on the client.

## 🔄 Cross-Module Communication

To maintain decoupling, modules **never** invoke each other's services directly. All communication is event-driven via the Shared Kernel.

**The Checkout Flow:**
1. User submits checkout from the UI.
2. `Orders` module handles the `CheckoutCommand` and persists the aggregate to its isolated schema.
3. `Orders` module publishes an `OrderCreatedIntegrationEvent` to the MediatR bus.
4. `Basket` module has an isolated `INotificationHandler` listening for this exact event.
5. `Basket` module reacts by automatically clearing the user's cart in Redis, completely unaware of the Orders module's implementation details.

## 🚀 Tech Stack
* **Backend:** .NET 9, ASP.NET Core Web API, Entity Framework Core, SQL Server, StackExchange.Redis.
* **Patterns:** MediatR (CQRS, Events), FluentValidation, Domain-Driven Design (Aggregates).
* **Frontend:** Angular 19+ (Standalone Components), RxJS (Reactive State), Tailwind CSS.

---

## 📝 Tech Debt & Architectural Decisions Log

| Phase | Context | Decision | Consequence/Future Action |
| :--- | :--- | :--- | :--- |
| **Backend Init** | Global exception handling vs MediatR pipeline validation. | Opted for `ValidationBehavior` in MediatR. | Prevents invalid state from reaching the domain, but requires a global exception middleware to map `ValidationException` to a 400 Bad Request. |
| **Basket** | Trusting client pricing in Basket state. | Currently, `UpdateBasketCommand` accepts unit prices from the frontend. | **Security Debt:** In production, the `Orders` module must re-query the `Catalog` to verify legitimate pricing during checkout to prevent payload tampering. |
| **Frontend State** | Angular State Management: RxJS vs Signals. | Used RxJS `BehaviorSubject` for cart state to handle reactive async updates. | Signals are the modern Angular standard for synchronous UI state. Future refactor planned to migrate `cartItems$` to `signal()` to reduce `AsyncPipe` boilerplate. |
| **Integration** | API Security & CORS. | Added a development CORS policy to allow `localhost:4200`. | **Security Debt:** Needs an Identity Provider (like Keycloak or Duende) to pass JWT bearer tokens instead of relying on hardcoded `buyerId` strings. |