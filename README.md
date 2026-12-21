# LocationVoitures.Api — TP Séance 3: ASP.NET Core RESTful Web API

## Overview

`LocationVoitures.Api` is a RESTful Web API built with **ASP.NET Core (.NET 10)** for managing car rental categories and vehicles. This project was completed as part of **TP Séance 3** (Web & Mobile Programming course, ENET'Com — University of Sfax).

It converts the data layer from **TP Séance 2** (ASP.NET Core MVC) into a clean REST API documented with **Swagger UI (OpenAPI)** and validated with **Postman**.

## Objectives

- Understand core RESTful Web API concepts (endpoints, routes, HTTP requests/responses, status codes, JSON serialization).
- Create and configure an ASP.NET Core Web API project with Swagger UI documentation.
- Reuse and integrate the Entity Framework Core data layer (`Models`, `DbContext`, `Repositories`) with SQL Server LocalDB.
- Prevent JSON circular reference errors on the 1-N relationship using `ReferenceHandler.IgnoreCycles`.
- Implement clean REST controllers inheriting from `ControllerBase` for both categories and vehicles.
- Test and automate API verification using a Postman Collection v2.1.

## Technologies & Tools

- **ASP.NET Core Web API** (`.NET 10.0`)
- **C#**
- **Entity Framework Core 10.0.15** (`SqlServer`, `Tools`, `Design`)
- **SQL Server LocalDB**
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore` `6.6.2`)
- **Repository Pattern** with Dependency Injection (`Scoped`)
- **Postman** (Collection v2.1 with automated `pm.test` checks)
- **Visual Studio / .NET CLI** & **Git / GitHub**

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (included with Visual Studio)
- Visual Studio 2022/2026 (optional) or VS Code
- [Postman](https://www.postman.com/downloads/) (to import and run the exported collection)
- EF Core CLI tool (optional if using Visual Studio Package Manager Console):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Installation & Configuration

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Maram304/LocationVoitures.Api.git
   cd LocationVoitures.Api
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Check the database connection string:**
   Open `appsettings.json` and confirm the LocalDB connection string matches your environment:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LocationVoituresApiDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

4. **Apply the EF Core migration to create the database:**
   - Using the **.NET CLI**:
     ```bash
     dotnet ef database update
     ```
   - Or using Visual Studio **Package Manager Console**:
     ```powershell
     Update-Database
     ```

## Running the Project

Start the API using the HTTPS or HTTP launch profile:

```bash
# HTTPS profile (default: https://localhost:7041 and http://localhost:5112)
dotnet run --launch-profile https

# HTTP profile (http://localhost:5112)
dotnet run --launch-profile http
```

Once running in `Development` mode, open **Swagger UI** in your browser:

- HTTPS: `https://localhost:7041/swagger`
- HTTP: `http://localhost:5112/swagger`

You can also test endpoints directly using `LocationVoitures.Api.http` or by importing `LocationVoitures_API.postman_collection.json` into Postman.

> **Note for Postman (HTTPS localhost):** Disable **SSL certificate verification** in Postman (`Settings > General > SSL certificate verification: OFF`) to allow requests to `https://localhost:7041` with the local development certificate.

## Lab Parts Summary

- **Part 0 — Core Web API Concepts:** Reviewed APIs, endpoints, routes, HTTP request/response structure, status codes (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `500`), and JSON serialization.
- **Part 1 — Project Setup & Swagger:** Configured the `LocationVoitures.Api` project on `.NET 10.0` with `Swashbuckle.AspNetCore` `6.6.2`, enabled Swagger UI in `Development`, and removed the default template files (`WeatherForecast.cs` and `WeatherForecastController.cs`).
- **Part 2 — Data Layer (from TP 2):**
  - Models: `CategoryVoiture` (without `IFormFile`) and `Voiture` with a 1-N foreign key relationship (`CategoryVoitureId`).
  - `ApplicationDbContext` with `DbSet<CategoryVoiture>` and `DbSet<Voiture>`.
  - Repositories: `ICategoryVoitureRepository` / `CategoryVoitureRepository` and `IVoitureRepository` / `VoitureRepository` (using `.Include(v => v.CategoryVoiture)` for eager loading and `GetByCategoryId`).
  - Registered repositories as `Scoped` services and enabled `ReferenceHandler.IgnoreCycles` in `Program.cs`.
  - Generated and applied `InitialApiMigration`.
- **Part 3 — Categories CRUD API:** Implemented `CategoriesController` (`/api/categories`) with clean HTTP method attributes.
- **Part 4 — Vehicles CRUD API:** Implemented `VoituresController` (`/api/voitures`) with full CRUD plus filtering by category (`/api/voitures/category/{categoryId}`).
- **Part 5 — Postman Testing:** Created and exported `LocationVoitures_API.postman_collection.json` (v2.1) with the `{{baseUrl}}` variable, `01 - Categories` and `02 - Voitures` folders, all CRUD requests, and automated `pm.test` assertions on `GET /api/categories`.

## Implemented Features & Endpoints

### Categories (`/api/categories`)

| Method | Endpoint | Description | Status Codes |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Retrieve all vehicle categories | `200 OK` |
| `GET` | `/api/categories/{id}` | Retrieve a category by ID | `200 OK`, `404 Not Found` |
| `POST` | `/api/categories` | Create a new category | `201 Created` |
| `PUT` | `/api/categories/{id}` | Update an existing category | `204 No Content`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/categories/{id}` | Delete a category by ID | `204 No Content`, `404 Not Found` |

**Example POST body (`/api/categories`):**
```json
{
  "libelle": "Économique",
  "description": "Citadines compactes et économiques",
  "imageUrl": "/images/categories/eco.jpg"
}
```

### Vehicles (`/api/voitures`)

| Method | Endpoint | Description | Status Codes |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/voitures` | Retrieve all vehicles (with linked category) | `200 OK` |
| `GET` | `/api/voitures/{id}` | Retrieve a vehicle by ID | `200 OK`, `404 Not Found` |
| `GET` | `/api/voitures/category/{categoryId}` | Filter vehicles by category ID | `200 OK` |
| `POST` | `/api/voitures` | Create a new vehicle | `201 Created` |
| `PUT` | `/api/voitures/{id}` | Update an existing vehicle | `204 No Content`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/voitures/{id}` | Delete a vehicle by ID | `204 No Content`, `404 Not Found` |

**Example POST body (`/api/voitures`):**
```json
{
  "marque": "Renault",
  "modele": "Clio 5",
  "matricule": "220-TN-1045",
  "annee": 2023,
  "prixJour": 85.00,
  "estDisponible": true,
  "categoryVoitureId": 1
}
```

## Project Structure

```text
LocationVoitures.Api/
├── Controllers/
│   ├── CategoriesController.cs
│   └── VoituresController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Migrations/
│   ├── 20261221105106_InitialApiMigration.cs
│   ├── 20261221105106_InitialApiMigration.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
├── Models/
│   ├── CategoryVoiture.cs
│   └── Voiture.cs
├── Properties/
│   └── launchSettings.json
├── Repositories/
│   ├── CategoryVoitureRepository.cs
│   ├── ICategoryVoitureRepository.cs
│   ├── IVoitureRepository.cs
│   └── VoitureRepository.cs
├── .gitattributes
├── .gitignore
├── appsettings.Development.json
├── appsettings.json
├── LocationVoitures.Api.csproj
├── LocationVoitures.Api.http
├── LocationVoitures.Api.slnx
├── LocationVoitures_API.postman_collection.json
├── Program.cs
└── README.md
```

## Verification Summary

All endpoints were tested against the running API and SQL Server LocalDB:
- Swagger OpenAPI specification (`/swagger/v1/swagger.json`) and Swagger UI (`/swagger/index.html`) returned `200 OK`.
- Full CRUD lifecycle for `/api/categories` (`201`, `200`, `404`, `400` on ID mismatch, `204` on update and delete).
- Full CRUD lifecycle for `/api/voitures`, including eager-loaded `categoryVoiture` properties, category filtering (`/api/voitures/category/{categoryId}`), `404` on missing or deleted records, and `204` on update and delete.

## Conclusion

This project delivers a clean, well-structured ASP.NET Core 10 RESTful Web API following the Repository Pattern and EF Core Code-First workflow. It fully implements the requirements of TP Séance 3 with Swagger documentation, a SQL Server LocalDB schema, and an exported Postman Collection ready for evaluation.
