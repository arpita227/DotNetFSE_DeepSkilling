// ============================================================
// Data/AppDbContext.cs
// ============================================================
// WHAT IS DbContext?
//   DbContext is the heart of EF Core. It plays three roles:
//
//   ① DATABASE SESSION
//      Manages the connection lifecycle to SQL Server.
//      You open it, use it, and dispose it (via `using`).
//
//   ② UNIT OF WORK
//      Tracks every change you make to your C# objects
//      (Add / Modify / Delete). When you call SaveChanges(),
//      EF Core batches all tracked changes into one transaction.
//
//   ③ REPOSITORY of DbSet<T>
//      Each DbSet<T> property represents one database table.
//      You query it with LINQ instead of raw SQL.
//
// TWO WAYS TO CONFIGURE THE CONNECTION STRING:
//   A) OnConfiguring()  → hard-coded / env-variable (shown here)
//   B) Constructor injection via DbContextOptions (ASP.NET Core way)
//      Both approaches are demonstrated below.
// ============================================================

using Microsoft.EntityFrameworkCore;
using RetailStoreDB.Models;

namespace RetailStoreDB.Data
{
    /// <summary>
    /// EF Core DbContext for the Retail Store.
    /// Represents a session with the SQL Server database and exposes
    /// DbSet properties for querying and saving Category / Product data.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // ── Constructor A: Parameterless (uses OnConfiguring) ──────
        // Used when there is NO dependency injection (console apps,
        // simple unit tests, or standalone tools).
        public AppDbContext() { }

        // ── Constructor B: Options-based (DI / ASP.NET Core way) ──
        // Used when the connection string is provided externally via
        // services.AddDbContext<AppDbContext>(options => ...) in
        // Program.cs or appsettings.json.
        // This constructor takes priority over OnConfiguring when options
        // are already configured — EF Core skips OnConfiguring in that case.
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // ── DbSet Properties ───────────────────────────────────────
        // Each DbSet<T> maps to one table in SQL Server.
        // EF Core pluralises the entity name by convention:
        //   DbSet<Product>  →  "Products"  table
        //   DbSet<Category> →  "Categories" table

        /// <summary>Maps to the "Products" table.</summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>Maps to the "Categories" table.</summary>
        public DbSet<Category> Categories { get; set; }

        // ── OnConfiguring ──────────────────────────────────────────
        // Called by EF Core when no options have been supplied via the
        // constructor (i.e., when using the parameterless constructor).
        // This is the simplest way to set a connection string in a
        // console app or quick prototype.
        //
        // ⚠ NOTE for ASP.NET Core: move the connection string to
        //   appsettings.json and register via builder.Services.AddDbContext()
        //   so the connection string is NOT hard-coded in source code.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Only configure if options haven't been set externally
            // (prevents overriding DI-supplied config when both constructors exist)
            if (!optionsBuilder.IsConfigured)
            {
                // ── Connection String ──────────────────────────────
                // Server=.              → local SQL Server (default instance)
                // Database=RetailStoreDB → DB name (EF creates it if not present)
                // Trusted_Connection=True → Windows Authentication (no password)
                // TrustServerCertificate=True → skips SSL cert check (dev only)
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=RetailStoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
                );

                // ── Optional: Log generated SQL to the console ─────
                // Uncomment to see the exact SQL EF Core produces:
                // optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
                //               .EnableSensitiveDataLogging();
            }
        }

        // ── OnModelCreating ────────────────────────────────────────
        // Fluent API: additional schema configuration beyond what
        // Data Annotations ([Required], [MaxLength]) can express.
        // Also used to seed initial / reference data.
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
            });

            // ── Product configuration ──────────────────────────────
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                // ── Relationship: many Products → one Category ──────
                // One Category has MANY Products.
                // One Product belongs to ONE Category.
                // OnDelete: Restrict prevents accidental category deletion
                //           when products still reference it.
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Seed Data (HasData) ────────────────────────────────
            // HasData() inserts these rows when EnsureCreated() or
            // 'dotnet ef database update' runs — only if they don't exist.
            // Useful for lookup / reference data.
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Clothing" },
                new Category { Id = 3, Name = "Home & Garden" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Wireless Headphones", Price = 2999.00m, CategoryId = 1 },
                new Product { Id = 2, Name = "Bluetooth Speaker",   Price = 1499.00m, CategoryId = 1 },
                new Product { Id = 3, Name = "Cotton T-Shirt",      Price =  499.00m, CategoryId = 2 },
                new Product { Id = 4, Name = "Garden Hose",         Price =  899.00m, CategoryId = 3 }
            );
        }
    }
}
