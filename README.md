# CACQSR - Clean Architecture with CQRS & MediatR

An enterprise-grade .NET Web API built following **Clean Architecture** principles, utilizing **CQRS (Command Query Responsibility Segregation)** pattern with **MediatR**, and documented seamlessly using **Scalar / OpenAPI**.

---

## 🚀 Key Features

*   **Clean Architecture:** Strict separation of concerns (Domain, Application, Infrastructure, Web API).
*   **CQRS Pattern:** Complete separation between Read (Queries) and Write (Commands) operations.
*   **MediatR:** In-process messaging mediator to decouple the Presentation layer from Business Logic.
*   **Input Validation:** Robust requests validation using **FluentValidation** pipeline behaviors.
*   **Database Management:** Entity Framework Core with Migrations ready to sync.
*   **Interactive API Docs:** Modern API testing interface using **Scalar / OpenAPI**.

---

## 🏗️ Architecture Layers

*   **`CACQSR.Domain`:** Contains Enterprise business rules, entities, and value objects. (No external dependencies).
*   **`CACQSR.Application`:** Contains application business rules, CQRS Commands/Queries, Handlers, and Interfaces.
*   **`CACQSR.Infrastructure`:** Contains external concerns such as Database Context (EF Core), Identity, and file storage implementations.
*   **`CACQSR.API`:** The presentation layer. Exposes REST Endpoints, handles HTTP requests, and acts as the entry point.

---

## 🛠️ Tech Stack & Tools

*   **Backend:** .NET 9.0 (C#)
*   **ORM:** Entity Framework Core
*   **Mediator:** MediatR
*   **Validation:** FluentValidation
*   **API UI:** Scalar (OpenAPI)

---

## 🚦 Getting Started

### Prerequisites
*   [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
*   IDE (Visual Studio 2022 / JetBrains Rider / VS Code)
