# 📘 AuditTrail API (.NET 8 + EF Core + SQL Server/LocalDB)

## 📌 Overview

This is a **.NET 8 Web API** that provides an **Audit Trail Service**.\
It compares objects **before** and **after** changes, logs only the
**changed fields**, and persists them with metadata:

-   **Timestamp** (UTC)
-   **User ID** (who made the change)
-   **Entity Name** (e.g., Customer, Order, Invoice)
-   **Entity ID** (optional business key)
-   **Audit Action** (`Created`, `Updated`, `Deleted`)

Designed with **enterprise quality** in mind: - Clean separation of
**Domain**, **Application**, **Infrastructure**, and **API** - **EF Core
persistence** - API-first with **Swagger** documentation

------------------------------------------------------------------------

## 🚀 Features

-   Track only changed fields on updates
-   Log all fields on create/delete
-   Supports `Created`, `Updated`, `Deleted`
-   Persist logs in **SQL Server** (or **LocalDB** for dev)
-   REST API endpoints:
    -   Log changes
    -   Query logs with pagination
    -   Clear logs
-   Swagger UI included

------------------------------------------------------------------------

## 📂 Solution Structure

    AuditTrailAPI/
     ┣ Domain/              # Entities, Enums
     ┣ Application/         # Services, Interfaces
     ┣ Infrastructure/      # EF Core Repository
     ┣ AuditTrailAPI/       # Web API (controllers, Program.cs)
     ┣ README.md
     ┣ .gitignore

------------------------------------------------------------------------

## ⚙️ Tech Stack

-   .NET 8 Web API
-   Entity Framework Core 8
-   SQL Server / LocalDB
-   Swagger / OpenAPI

------------------------------------------------------------------------

## 🛠️ Setup Instructions

### 1️⃣ Clone Repo

``` bash
git clone https://github.com/<your-username>/AuditTrailApi.git
cd AuditTrailApi
```

### 2️⃣ Configure DB Connection

Default uses LocalDB (works out of the box with Visual Studio):

``` json
"ConnectionStrings": {
  "AuditDb": "Server=(localdb)\\mssqllocaldb;Database=AuditTrailDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

For SQL Server, update `appsettings.json`:

``` json
"AuditDb": "Server=YOUR_SERVER;Database=AuditTrailDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

------------------------------------------------------------------------

### 3️⃣ Run Migrations

``` bash
dotnet ef migrations add Init
dotnet ef database update
```

------------------------------------------------------------------------

### 4️⃣ Run the API

``` bash
dotnet run --project AuditTrailAPI
```

Swagger UI → <https://localhost:5001/swagger>

------------------------------------------------------------------------

## 📡 API Usage Examples

### Log Created

``` http
POST /api/audittrail/log?action=Created&userId=u123
{
  "entityName": "Customer",
  "entityId": "42",
  "after": { "id": 42, "name": "John", "age": 30 }
}
```

### Log Updated

``` http
POST /api/audittrail/log?action=Updated&userId=u123
{
  "entityName": "Customer",
  "entityId": "42",
  "before": { "id": 42, "name": "John", "age": 30 },
  "after":  { "id": 42, "name": "Johnny", "age": 31 }
}
```

### Query Logs

``` http
GET /api/audittrail?entityName=Customer&entityId=42&page=1&pageSize=10
```

------------------------------------------------------------------------

## 🎯 Why this design?

-   **Clean Architecture**: Domain, Application, Infrastructure, API
    separation
-   **Repository Pattern**: EF Core can be swapped for NoSQL, Kafka,
    etc.
-   **Durability**: DB persistence ensures compliance (GDPR, SOX, HIPAA)
-   **Scalability**: Partitioning, async inserts, archiving possible
-   **Security Ready**: Only inserts allowed, no updates to logs

------------------------------------------------------------------------

## 👨‍💻 Author

Shashi Shanker\
Senior Software Developer \| Fullstack .NET \| Techno-Managerial
Aspirant
