# 🏬 Store Inventory Management API

A **full-featured ASP.NET Core Web API** for managing store inventory, built with **C#, Entity Framework Core, and SQL Server**. This project demonstrates practical skills in building scalable REST APIs, clean architecture, and database management—perfect for showcasing in your portfolio as a junior developer.

---

## 🔥 Features

- **Products**
  - Create, Read, Update, Delete (CRUD)
  - Search, filtering, and pagination
- **Categories**
  - CRUD operations
- **Inventories**
  - Track stock levels for products
- **Seed Data**
  - Automatically populate database with sample products, categories, and inventory
- **Clean Architecture**
  - Layered design: Controllers → Services → Repositories → DbContext
- **Unit & Integration Tests**
  - Ensures reliability and correct functionality
- **RESTful Endpoints**
  - Easy to integrate with any frontend or third-party service

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET Core 9
- **ORM:** Entity Framework Core 9
- **Database:** SQL Server
- **Testing:** xUnit, EF Core In-Memory Database

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Optional: Visual Studio Code or Visual Studio

### Setup

1. Clone the repository:

```bash
git clone https://github.com/Lesego-1/Store-Inventory-Management-API.git
cd store-inventory-api
````

2. Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=StoreInventoryDb;Trusted_Connection=True;"
}
```

3. Apply migrations and seed the database:

```bash
cd StoreInventory.Api
dotnet ef database update
```

4. Run the API:

```bash
dotnet run
```

---

## 🧩 API Endpoints

### Products

| Method | Endpoint              | Description                            |
| ------ | --------------------- | -------------------------------------- |
| GET    | `/api/product`        | Get all products                       |
| GET    | `/api/product/filter` | Get products with filters & pagination |
| POST   | `/api/product`        | Add a new product                      |
| PUT    | `/api/product/{id}`   | Update a product                       |
| DELETE | `/api/product/{id}`   | Delete a product                       |

### Categories & Inventories

* Similar endpoints: `/api/category` and `/api/inventory`
* Full CRUD support

---

## 💡 Key Concepts Demonstrated

* **Clean Architecture**: Separation of concerns for maintainable code
* **Entity Framework Core**: Code-first migrations, DbContext, relationships
* **Pagination & Filtering**: Efficient database querying
* **Unit & Integration Testing**: Ensuring reliable API endpoints
* **RESTful API Design**: Proper HTTP verbs and status codes

---

## 📈 Future Improvements

* JWT Authentication & Authorization
* Role-based access control for admin vs. regular users
* Advanced inventory reporting and analytics
* Dockerization for containerized deployment

---

## 📂 Project Structure

```
StoreInventory.Api/
├── Controllers/       # API endpoints
├── Services/          # Business logic
├── Repositories/      # Database access
├── Data/              # DbContext & migrations
├── Models/            # Entity definitions
├── Program.cs         # Entry point
├── appsettings.json   # Configuration
```

---

## 👨‍💻 Author

**Lesego Dhlamini** – [GitHub](https://github.com/Lesego-1) | [LinkedIn](http://linkedin.com/in/lesego-d-a5a7372a0/)
