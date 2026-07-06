// ============================================================
// Program.cs  –  Console App Entry Point (Lab 1)
// ============================================================
//
// This file demonstrates:
//   • Wiring EF Core with a SQL Server connection string
//   • EnsureCreated() to auto-build the DB schema on first run
//   • CRUD operations using LINQ (no raw SQL written by us)
//   • Async queries (.ToListAsync, .FirstOrDefaultAsync)
//   • Change tracking and SaveChangesAsync
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailInventory.Data;
using RetailInventory.Models;

// ── 1. Setup Dependency Injection container ────────────────────
// In a console app we manually build the service collection.
// In a Web API this is done inside builder.Services.
var services = new ServiceCollection();

// ── Register DbContext with SQL Server provider ────────────────
// Replace the connection string below with your SQL Server details.
// Format: Server=<host>;Database=<dbname>;Trusted_Connection=True;
const string connectionString =
    "Server=.;Database=RetailInventoryDB;Trusted_Connection=True;TrustServerCertificate=True;";

services.AddDbContext<RetailContext>(options =>
    options.UseSqlServer(connectionString)
           // EnableSensitiveDataLogging logs parameter values in queries (dev only)
           .EnableSensitiveDataLogging()
           // LogTo writes generated SQL to the console so you can see
           // exactly what SQL EF Core is producing from your LINQ
           .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
);

var serviceProvider = services.BuildServiceProvider();

// ── 2. Obtain the DbContext from DI ───────────────────────────
using var context = serviceProvider.GetRequiredService<RetailContext>();

Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║   Retail Inventory – EF Core Lab 1           ║");
Console.WriteLine("╚══════════════════════════════════════════════╝\n");

// ── 3. Ensure the database + schema exist ─────────────────────
// EnsureCreated():
//   • Checks if the DB exists. If not, creates it.
//   • Applies the schema (tables, indexes) based on the model.
//   • Also applies HasData() seed records.
//   NOTE: Does NOT use migrations. For migrations use:
//         dotnet ef migrations add InitialCreate
//         dotnet ef database update
Console.WriteLine("► Ensuring database is created...");
await context.Database.EnsureCreatedAsync();
Console.WriteLine("  Database ready.\n");

// ── 4. READ – Query all categories (SELECT with no filter) ─────
// LINQ → SQL: SELECT * FROM Categories
Console.WriteLine("► All Categories:");
var categories = await context.Categories.ToListAsync();
foreach (var cat in categories)
    Console.WriteLine($"  [{cat.Id}] {cat.Name} – {cat.Description}");

// ── 5. READ – Query products with JOIN to Category ─────────────
// .Include() tells EF to generate a JOIN (Eager Loading)
// LINQ → SQL: SELECT p.*, c.* FROM Products p JOIN Categories c ON ...
Console.WriteLine("\n► Products with their Categories:");
var products = await context.Products
    .Include(p => p.Category)
    .Include(p => p.StockLevel)
    .ToListAsync();

foreach (var p in products)
{
    string stockStatus = p.StockLevel?.NeedsReorder == true ? "⚠ REORDER" : "✓ OK";
    Console.WriteLine(
        $"  [{p.Id}] {p.Name} | SKU: {p.SKU} | ₹{p.Price:N2} " +
        $"| Category: {p.Category.Name} " +
        $"| Stock: {p.StockLevel?.QuantityInStock ?? 0} {stockStatus}"
    );
}

// ── 6. READ – LINQ filtering (WHERE clause) ───────────────────
// LINQ → SQL: SELECT ... WHERE QuantityInStock <= ReorderLevel
Console.WriteLine("\n► Products that need reordering:");
var lowStock = await context.Products
    .Include(p => p.StockLevel)
    .Where(p => p.StockLevel != null &&
                p.StockLevel.QuantityInStock <= p.StockLevel.ReorderLevel)
    .ToListAsync();

if (!lowStock.Any())
    Console.WriteLine("  None – all stock levels are healthy.");
else
    foreach (var p in lowStock)
        Console.WriteLine($"  ⚠ {p.Name} – only {p.StockLevel!.QuantityInStock} units left!");

// ── 7. CREATE – Add a new product (INSERT) ───────────────────
// EF Core tracks the new object and generates INSERT on SaveChanges
Console.WriteLine("\n► Adding a new product...");
var newProduct = new Product
{
    Name       = "Smart Watch",
    SKU        = "ELEC-003",
    Price      = 5999.00m,
    CategoryId = 1,           // Electronics
    Metadata   = new ProductMetadata
    {
        Manufacturer    = "TechBrand",
        CountryOfOrigin = "India",
        WarrantyPeriod  = "1 year",
        Tags            = new List<string> { "wearable", "smart", "fitness" }
    }
};
context.Products.Add(newProduct);

var newStock = new StockLevel
{
    Product          = newProduct,  // EF Core resolves FK automatically
    QuantityInStock  = 30,
    ReorderLevel     = 5,
    LastRestocked    = DateTime.Today
};
context.StockLevels.Add(newStock);

// SaveChangesAsync → wraps INSERT statements in a transaction
int rowsAffected = await context.SaveChangesAsync();
Console.WriteLine($"  Saved {rowsAffected} row(s). New Product ID = {newProduct.Id}");

// ── 8. UPDATE – Modify an existing record ─────────────────────
// EF Core's change tracker detects property changes and
// generates UPDATE only for the changed columns.
Console.WriteLine("\n► Updating price of product ID 1...");
var headphones = await context.Products.FindAsync(1);
if (headphones is not null)
{
    headphones.Price = 3299.00m;            // change tracked automatically
    await context.SaveChangesAsync();       // → UPDATE Products SET Price=... WHERE Id=1
    Console.WriteLine($"  Updated price to ₹{headphones.Price:N2}");
}

// ── 9. DELETE – Remove a record ───────────────────────────────
// EF Core marks the entity as Deleted; SaveChanges → DELETE statement
Console.WriteLine("\n► Deleting the newly added Smart Watch...");
var smartWatch = await context.Products
    .Include(p => p.StockLevel)
    .FirstOrDefaultAsync(p => p.SKU == "ELEC-003");

if (smartWatch is not null)
{
    if (smartWatch.StockLevel is not null)
        context.StockLevels.Remove(smartWatch.StockLevel); // remove dependent first

    context.Products.Remove(smartWatch);
    await context.SaveChangesAsync();
    Console.WriteLine("  Smart Watch deleted.");
}

// ── 10. Summary ───────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║  Lab 1 Complete – ORM Concepts Demonstrated  ║");
Console.WriteLine("╠══════════════════════════════════════════════╣");
Console.WriteLine("║  ✓ C# classes mapped to SQL tables (ORM)     ║");
Console.WriteLine("║  ✓ DbContext as session + unit of work        ║");
Console.WriteLine("║  ✓ LINQ queries → generated SQL (no raw SQL)  ║");
Console.WriteLine("║  ✓ Navigation properties for JOINs            ║");
Console.WriteLine("║  ✓ Async queries (.ToListAsync)               ║");
Console.WriteLine("║  ✓ Change tracking → INSERT / UPDATE / DELETE ║");
Console.WriteLine("║  ✓ EF Core 8 JSON column (ProductMetadata)   ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
