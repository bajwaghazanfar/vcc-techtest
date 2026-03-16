# Product Pricing Management - Full Stack Assessment

This repository contains a full-stack .NET 9 solution for managing product pricing, applying discounts, and tracking price history. It consists of an ASP.NET Core Web API and a Blazor Server frontend, orchestrated using .NET Aspire.

## 🚀 Technologies Used
* **Backend:** .NET 9 Web API
* **Frontend:** .NET 9 Blazor (Interactive Server Mode)
* **UI Components:** Radzen Blazor Components
* **Orchestration:** .NET Aspire (Service Discovery & App Host)
* **Testing:** NUnit & Moq (Testing Domain Entities & Controllers)
* **Documentation:** OpenAPI / Swagger

## 📁 Solution Structure
The solution is divided into four main projects:
1. `TechTest.AppHost`: The .NET Aspire orchestrator. This wires the API and Client together and handles service discovery (`http://api`) so no ports need to be hardcoded.
2. `TechTest.Api`: The backend REST API. Features a **Rich Domain Model** where business logic (discounts, history tracking) is strictly encapsulated within the `Product` entity. Data is stored in an in-memory collection.
3. `TechTest.Client`: The Blazor frontend. Uses a typed `ProductApiService` to communicate with the API and Radzen components for a clean, responsive UI.
4. `TechTest.Api.Tests`: NUnit test project covering the domain business rules and API controller responses.

## 🛠️ How to Run the Project Locally

Because this project uses **.NET Aspire**, you do not need to start the API and the Client separately. Aspire handles it for you.

### Prerequisites
* .NET 9 SDK installed.
* .NET Aspire workload installed (`dotnet workload update` and `dotnet workload install aspire`).

### Using Visual Studio or Rider
1. Open the `TechTest.sln` file.
2. Set **`TechTest.AppHost`** as your one and only **Startup Project**.
3. Press **F5** (or Run).
4. The **.NET Aspire Dashboard** will open in your browser. From there, you can easily click the endpoints to view the Blazor App or the API.

### Using the .NET CLI
1. Open your terminal at the root of the solution.
2. Navigate to the AppHost directory:
   ```bash
   cd TechTest.AppHost
