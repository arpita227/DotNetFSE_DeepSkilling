// ============================================================
// Data/RetailContext.cs  –  The EF Core DbContext
// ============================================================
//
// WHAT IS DbContext?
//   DbContext is the central class in EF Core. It acts as:
//   ① A session with the database (manages connection lifetime)
//   ② A Unit of Work (tracks all changes until SaveChanges() is called)
//   ③ A repository of DbSet<T> properties, one per entity/table
//
// HOW ORM WORKS THROUGH DbContext:
//   C# Object Graph    ←── DbContext ──→   SQL Server Tables
//   ─────────────────────────────────────────────────────────
//   DbSet<Category>                          Categories table
//   DbSet<Product>                           Products table
//   DbSet<StockLevel>                        StockLevels table
//
// QUERY FLOW (Code → SQL):
//   var products = await context.Products         ← DbSet
//       .Where(p => p.Price > 100)               ← LINQ → WHERE clause
//       .Include(p => p.Category)                ← JOIN Categories
//       .ToListAsync();                           ← executes SQL
//
// CHANGE TRACKING FLOW:
//   context.Products.Add(newProduct);  ← marks entity as "Added"
//   await context.SaveChangesAsync();  ← generates INSERT statement
// ============================================================

using Microsoft.EntityFrameworkCore;
using RetailInventory.Models;

namespace RetailInventory.Data
{
    /// <summary>
    /// EF Core DbContext for the Retail Inventory system.
    /// Represents a session with the SQL Server database.
    /// </summary>
    public class RetailContext : DbContext
    {
        // ── Constructor ────────────────────────────────────────────
        // Accepts DbContextOptions so the connection string can be
        // injected externally (from appsettings.json or unit tests).
        public RetailContext(DbContextOptions<RetailContext> options)
            : base(options)
        {
        }

        // ── DbSet Properties ───────────────────────────────────────
        // Each DbSet<T> maps to one database table.
        // EF Core uses the property name (pluralised by convention)
        // as the table name: Categories, Products, StockLevels.

        /// <summary>Maps to the "Categories" table.</summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>Maps to the "Products" table.</summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>Maps to the "StockLevels" table.</summary>
        public DbSet<StockLevel> StockLevels { get; set; }

        // ── OnModelCreating ────────────────────────────────────────
        // Fluent API: fine-grained configuration that goes beyond
        // what Data Annotations ([Required], [MaxLength], etc.) offer.
        // Equivalent to the old EntityTypeConfiguration in EF6.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Category configuration ─────────────────────────────
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.Description)
                      .HasMaxLength(500);
            });

            // ── Product configuration ──────────────────────────────
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.SKU)
                      .IsRequired()
                      .HasMaxLength(50);

                // Unique constraint on SKU – no two products share a code
                entity.HasIndex(p => p.SKU)
                      .IsUnique();

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                // ── Many-to-one: Product → Category ─────────────────
                // One Category has MANY Products.
                // One Product belongs to ONE Category.
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete

                // ── One-to-one: Product ↔ StockLevel ─────────────────
                entity.HasOne(p => p.StockLevel)
                      .WithOne(s => s.Product)
                      .HasForeignKey<StockLevel>(s => s.ProductId);

                // ── EF Core 8.0: JSON Column Mapping ──────────────────
                // ProductMetadata is stored as a JSON string in a single
                // "Metadata" column. No separate table is created.
                // SQL Server stores it as: Metadata NVARCHAR(MAX)
                entity.OwnsOne(p => p.Metadata, metadata =>
                {
                    metadata.ToJson();  // EF Core 8 JSON column feature
                });
            });

            // ── StockLevel configuration ───────────────────────────
            modelBuilder.Entity<StockLevel>(entity =>
            {
                entity.HasKey(s => s.Id);

                // Unique index on ProductId ensures 1-to-1 relationship
                entity.HasIndex(s => s.ProductId)
                      .IsUnique();

                entity.Property(s => s.QuantityInStock)
                      .IsRequired();

                entity.Property(s => s.ReorderLevel)
                      .IsRequired()
                      .HasDefaultValue(10);
            });

            // ── Seed Data ──────────────────────────────────────────
            // HasData() inserts rows when migrations are applied.
            // Useful for lookup / reference data that should always exist.
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics",   Description = "Gadgets and devices" },
                new Category { Id = 2, Name = "Clothing",      Description = "Apparel and accessories" },
                new Category { Id = 3, Name = "Home & Garden", Description = "Household essentials" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Wireless Headphones", SKU = "ELEC-001", Price = 2999.00m, CategoryId = 1 },
                new Product { Id = 2, Name = "Bluetooth Speaker",   SKU = "ELEC-002", Price = 1499.00m, CategoryId = 1 },
                new Product { Id = 3, Name = "Cotton T-Shirt",      SKU = "CLTH-001", Price =  499.00m, CategoryId = 2 }
            );

            modelBuilder.Entity<StockLevel>().HasData(
                new StockLevel { Id = 1, ProductId = 1, QuantityInStock = 50,  ReorderLevel = 10, LastRestocked = new DateTime(2026, 6, 1) },
                new StockLevel { Id = 2, ProductId = 2, QuantityInStock = 5,   ReorderLevel = 10, LastRestocked = new DateTime(2026, 5, 15) },
                new StockLevel { Id = 3, ProductId = 3, QuantityInStock = 200, ReorderLevel = 20, LastRestocked = new DateTime(2026, 6, 20) }
            );
        }
    }
}
