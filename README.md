# Product Microservice

This microservice manages **products** including CRUD operations, database migrations, and seeded sample data. It is built with **ASP.NET Core 9** and **Entity Framework Core** using **MySQL**.

---

## 🛠 Prerequisites

- .NET 9 SDK  
- MySQL Server (>= 8.0)  
- Visual Studio 2022 / VS Code  
- (Optional) Docker if running MySQL in a container

---

## ⚙️ Configuration

1. **Connection String**: Update `appsettings.json` with your MySQL database credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=ProductsDb;user=root;password=YourPassword;TreatTinyAsBoolean=true;SslMode=none;"
  }
}
```

---

## 🚀 Running the Microservice

1. Restore packages:

```bash
dotnet restore
```


> If you’ve configured automatic migration and seeding in `Program.cs`, this happens automatically at startup.

2. Run the service:

```bash
dotnet run
```

By default, the service will start on `http://localhost:5000;` or `https://localhost:5001`.


