# **📅 Day 1 — Project Setup & Architecture (6 hours)**

**Goal:** Set up the project foundation and architecture.

### Tasks:

1. **Create the Solution + API Project**

   * `dotnet new webapi -n StoreInventory.Api`
   * Add folders: `Models`, `Data`, `Repositories`, `Services`, `Controllers`
2. **Install EF Core + SQL Server packages**

   ```
   dotnet add package Microsoft.EntityFrameworkCore
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```
3. **Set up SQL Server connection string**

   * Use local SQL Server or SQL Server Express.
4. **Create the DbContext**

   * `StoreContext` with `DbSet<Product>`, `DbSet<Category>`, `DbSet<Inventory>`
5. **Define Models**

   * Product: Id, Name, Description, Price, CategoryId
   * Category: Id, Name
   * Inventory: Id, ProductId, Quantity
6. **Plan clean architecture boundaries**

   * Controllers → Services → Repositories → DbContext

**Output by end of day:**
✔ Project skeleton ready
✔ Database connection ready
✔ Models + DbContext created

---

# **📅 Day 2 — Database & EF Core Migrations (6 hours)**

**Goal:** Build and connect the database.

### Tasks:

1. Set up EF Core relationships using Fluent API or conventions.
2. Create migration:

   ```
   dotnet ef migrations add InitialCreate
   ```
3. Update database:

   ```
   dotnet ef database update
   ```
4. Add **seed data** option

   * Use `ModelBuilder.Entity<Category>().HasData(...)`
   * Basic seeded categories & a few products
5. Test database using basic `dotnet watch` + Swagger

**Output by end of day:**
✔ Database created
✔ Tables populated with seed data
✔ Verified via Swagger or SQL Server Management Studio

---

# **📅 Day 3 — Repository Layer (6 hours)**

**Goal:** Build data access layer.

### Tasks:

1. Create generic repository interface:

   * `IRepository<T>`
2. Create concrete repositories:

   * `ProductRepository`
   * `CategoryRepository`
   * `InventoryRepository`
3. Implement CRUD + pagination support:

   * `GetAll(int page, int pageSize)`
   * `Find(Expression<Func<T,bool>> predicate)`
4. Register repositories in DI container (`Program.cs`)

**Output by end of day:**
✔ Fully working repository layer
✔ Pagination + filtering support
✔ Compiles and connected to database

---

# **📅 Day 4 — Service Layer (6 hours)**

**Goal:** Business logic implementation.

### Tasks:

1. Create service interfaces:

   * `IProductService`
   * `ICategoryService`
   * `IInventoryService`
2. Implement business logic:

   * Create product/category
   * Update
   * Delete
   * Search product by name/category
   * Update inventory quantities
3. Add validation rules (simple manual checks or FluentValidation)
4. Register services in DI container.

**Output by end of day:**
✔ Services fully implemented
✔ Validations working
✔ All business logic in place

---

# **📅 Day 5 — Controllers + Endpoints (6 hours)**

**Goal:** Build clean REST API endpoints.

### Tasks:

1. Create controllers:

   * `ProductsController`
   * `CategoriesController`
   * `InventoriesController`
2. Endpoints to implement:

   * GET all
   * GET by id
   * POST
   * PUT
   * DELETE
   * Search & pagination (e.g., `/api/products?search=phone&page=1&pageSize=10`)
3. Set up Swagger annotations + responses
4. Test endpoints thoroughly with Postman or Swagger.

**Output by end of day:**
✔ All CRUD endpoints working
✔ Search/pagination implemented
✔ Inventory management working
✔ API usable end to end

---

# **📅 Day 6 — xUnit Tests (6 hours)**

**Goal:** Add automated tests for key functionality.

### Tasks:

1. Create test project:

   ```
   dotnet new xunit -n StoreInventory.Tests
   ```
2. Add packages:

   * `Microsoft.EntityFrameworkCore.InMemory`
3. Write tests for:

   * ProductService CRUD
   * CategoryService
   * Inventory adjustments
   * Search + pagination
4. Run tests & fix bugs.

**Output by end of day:**
✔ Unit tests for services
✔ In-memory EF testing
✔ Basic code coverage for core components

---

# **📅 Day 7 — Polishing, Documentation, Deployment (6 hours)**

**Goal:** Make it production-ready + prepare for portfolio.

### Tasks:

1. Refactor code for:

   * Clean naming
   * Code readability
   * Removing duplication
2. Add global exception handling middleware.
3. Write documentation:

   * README.md
   * API Endpoint list
   * How to run (SQL setup, migrations, etc.)
   * Architecture diagram (simple)
4. Add versioning (optional but nice)
5. Push to GitHub (commit history clean & professional)

**Output by end of day:**
✔ Fully documented project
✔ Clean, professional code
✔ Ready for portfolio
✔ GitHub link you can share with employers
