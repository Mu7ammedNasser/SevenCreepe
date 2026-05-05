# SevenCreepe
# E-Commerce APIs

A backend solution for an E-Commerce application built with **.NET 9**, implementing an N-Tier architecture for clean separation of concerns, scalability, and maintainability.

## 🏗️ Architecture & Project Structure

The solution consists of the following structured layers:

*   **`ECommerce.API`** (Presentation Layer): Asp.Net Core Web API project exposing endpoints to interact with the system.
*   **`ECommerce.BLL`** (Business Logic Layer): Contains the core business rules, services, operations, and application logic.
*   **`ECommerce.DAL`** (Data Access Layer): Handles the database context, models/entities, and repository implementations.
*   **`ECommerce.Common`** (Common Layer): Holds shared resources, constants, cross-cutting concerns, and shared generic tools (e.g., standard responses like `GeneralResult`).

## 🚀 Tech Stack

*   **Framework:** .NET 9
*   **Language:** C#
*   **Architecture:** N-Tier / Clean Architecture principles

## 🛠️ Getting Started

### Prerequisites

*   [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
*   IDE (Visual Studio 2022, JetBrains Rider, or VS Code)
*   SQL Server (or your preferred database)

### Installation & Setup

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/Mu7ammedNasser/E-Commerce-APIs.git
    cd E-Commerce-APIs/ECommerce
    ```

2.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```

3.  **Apply Database Migrations** (ensure your connection string in `appsettings.json` is configured):
    ```bash
    dotnet ef database update --project ECommerce.DAL --startup-project ECommerce.API
    ```

4.  **Run the application:**
    ```bash
    dotnet run --project ECommerce.API
    ```

## 🔌 API Documentation

Once the application is running, navigate to the Swagger UI to view and test the API endpoints:
*   `https://localhost:<port>/swagger` (or `http://localhost:<port>/swagger`)

*Developed by [Muhammed Nasser](https://github.com/Mu7ammedNasser)*
