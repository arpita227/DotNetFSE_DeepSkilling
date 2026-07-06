// ============================================================
// Program.cs  –  Console App Entry Point (Lab 2)
// ============================================================
//
// Lab 2 Objective:
//   Configure DbContext and connect to SQL Server.
//   Demonstrate that EF Core can:
//     ✓ Create the database + schema (EnsureCreated)
//     ✓ Run a SELECT query (READ)
//     ✓ Insert a new category and product (CREATE)
//     ✓ Filter products by category (LINQ WHERE)
//     ✓ Update a product's price (UPDATE)
//     ✓ Delete a product (DELETE)
//
// This file uses AppDbContext via the PARAMETERLESS CONSTRUCTOR
// (OnConfiguring approach) — the simplest pattern for a console app.
// For ASP.NET Core the DI/appsettings approach is preferred.
// ============================================================

using Microsoft.EntityFrameworkCore;
using RetailStoreDB.Data;
using RetailStoreDB.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║  Retail Store DB  –  EF Core Lab 2               ║");
Console.WriteLine("║  Setting Up the Database Context                  ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.WriteLine();

// ── 1. Create DbContext (parameterless – uses OnConfiguring) ───
// The `using` keyword ensures the context (and DB connection)
// is properly disposed when the block exits.
using var context = new AppDbContext();

// ── 2. EnsureCreated: create DB + schema if they don't exist ──
// • Checks whether "RetailStoreDB" database exists in SQL Server
// • If not, creates it and applies the schema (tables + indexes)
//   based on the entity classes (Category, Product)
// • Also inserts HasData() seed records
// NOTE: EnsureCreated does NOT use Migrations. Use
//       `dotnet ef migrations add` + `database update` for prod.
Console.WriteLine("► Step 1: Ensuring database and tables are created...");
bool created = await context.Database.EnsureCreatedAsync();
Console.WriteLine(created
    ? "  ✓ Database was created fresh with schema + seed data."
    : "  ✓ Database already exists — no changes made.");
Console.WriteLine();

// ── 3. READ: List all Categories ──────────────────────────────
// LINQ → SQL:  SELECT Id, Name FROM Categories
Console.WriteLine("► Step 2: All Categories in the database:");
var categories = await context.Categories.ToListAsync();
foreach (var cat in categories)
    Console.WriteLine($"  [{cat.Id}] {cat.Name}");
Console.WriteLine();

// ── 4. READ: Products with Category (EAGER LOADING via JOIN) ──
// .Include() → generates a JOIN between Products & Categories
// LINQ → SQL:  SELECT p.*, c.* FROM Products p
//              JOIN Categories c ON p.CategoryId = c.Id
Console.WriteLine("► Step 3: All Products with their Categories:");
var allProducts = await context.Products
    .Include(p => p.Category)
    .ToListAsync();

foreach (var p in allProducts)
    Console.WriteLine($"  [{p.Id}] {p.Name,-25} ₹{p.Price,8:N2}  │  {p.Category.Name}");
Console.WriteLine();

// ── 5. CREATE: Add a new Category + Product ───────────────────
// EF tracks new objects as "Added".
// SaveChangesAsync() → generates INSERT statements inside a transaction.
Console.WriteLine("► Step 4: Adding new Category 'Sports' and a product...");

var sportsCategory = new Category { Name = "Sports" };
context.Categories.Add(sportsCategory);
await context.SaveChangesAsync();   // Save category first to get its Id

var cricketBat = new Product
{
    Name       = "Cricket Bat",
    Price      = 1299.00m,
    CategoryId = sportsCategory.Id  // FK assigned from just-saved category
};
context.Products.Add(cricketBat);
int rows = await context.SaveChangesAsync();
Console.WriteLine($"  ✓ Saved {rows} row(s). New product ID = {cricketBat.Id}, CategoryId = {cricketBat.CategoryId}");
Console.WriteLine();

// ── 6. FILTER: LINQ WHERE clause ──────────────────────────────
// LINQ → SQL:  SELECT * FROM Products WHERE CategoryId = 1
Console.WriteLine("► Step 5: Electronics products only (LINQ WHERE):");
var electronics = await context.Products
    .Include(p => p.Category)
    .Where(p => p.Category.Name == "Electronics")
    .ToListAsync();

foreach (var p in electronics)
    Console.WriteLine($"  {p.Name} – ₹{p.Price:N2}");
Console.WriteLine();

// ── 7. UPDATE: Modify an existing record ──────────────────────
// EF Core's change tracker detects property changes automatically.
// SaveChanges() → generates UPDATE only for the changed columns.
// LINQ → SQL:  UPDATE Products SET Price = @newPrice WHERE Id = @id
Console.WriteLine("► Step 6: Updating Wireless Headphones price to ₹2,499...");
var headphones = await context.Products
    .FirstOrDefaultAsync(p => p.Name == "Wireless Headphones");

if (headphones is not null)
{
    headphones.Price = 2499.00m;          // change tracker detects this
    await context.SaveChangesAsync();     // → UPDATE Products SET Price=2499 WHERE Id=1
    Console.WriteLine($"  ✓ Updated: {headphones.Name} → ₹{headphones.Price:N2}");
}
Console.WriteLine();

// ── 8. DELETE: Remove a record ────────────────────────────────
// EF Core marks the entity as "Deleted".
// SaveChanges() → generates DELETE statement.
// LINQ → SQL:  DELETE FROM Products WHERE Id = @id
Console.WriteLine("► Step 7: Deleting the newly added Cricket Bat...");
var batToDelete = await context.Products
    .FirstOrDefaultAsync(p => p.Name == "Cricket Bat");

if (batToDelete is not null)
{
    context.Products.Remove(batToDelete);
    await context.SaveChangesAsync();
    Console.WriteLine("  ✓ Cricket Bat deleted.");

    // Also clean up the Sports category we added
    context.Categories.Remove(sportsCategory);
    await context.SaveChangesAsync();
    Console.WriteLine("  ✓ Sports category deleted.");
}
Console.WriteLine();

// ── 9. Summary ────────────────────────────────────────────────
Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║   Lab 2 Complete – DbContext Setup Demonstrated  ║");
Console.WriteLine("╠══════════════════════════════════════════════════╣");
Console.WriteLine("║  ✓ Category & Product models defined (Code-First) ║");
Console.WriteLine("║  ✓ AppDbContext with OnConfiguring()              ║");
Console.WriteLine("║  ✓ Connection string in appsettings.json          ║");
Console.WriteLine("║  ✓ EnsureCreated() → DB schema auto-created       ║");
Console.WriteLine("║  ✓ DbSet<T> → LINQ queries → generated SQL        ║");
Console.WriteLine("║  ✓ Navigation property + .Include() for JOINs     ║");
Console.WriteLine("║  ✓ Change Tracking: INSERT / UPDATE / DELETE       ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
