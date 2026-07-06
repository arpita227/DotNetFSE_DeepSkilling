// ============================================================
// Models/Product.cs
// ============================================================
// ORM CONCEPT:
//   Maps to the "Products" table in SQL Server.
//
//   C# Property          SQL Column
//   ─────────────────────────────────────────────────
//   Id                   Id INT PK IDENTITY
//   Name                 Name NVARCHAR(200) NOT NULL
//   SKU                  SKU NVARCHAR(50) NOT NULL
//   Price                Price DECIMAL(18,2) NOT NULL
//   CategoryId           CategoryId INT FK → Categories(Id)
//   Category             (navigation – no column; used for JOIN)
//   StockLevel           (navigation – no column; 1-to-1 with StockLevels)
//
// EF Core 8.0 FEATURE – JSON Column Mapping:
//   The "Metadata" property is stored as a single JSON column in SQL
//   using EF Core 8's native JSON column support (OwnsOne / ToJson()).
//   This avoids creating a separate normalised table for loose key-value data.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetailInventory.Models
{
    /// <summary>
    /// Represents a product in the retail store.
    /// EF Core maps this to the "Products" table.
    /// </summary>
    public class Product
    {
        // Primary Key (convention-based)
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        // Stock Keeping Unit – unique product code
        [Required]
        [MaxLength(50)]
        public string SKU { get; set; } = string.Empty;

        // DECIMAL(18,2) precision – important for monetary values
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // ── Foreign Key ────────────────────────────────────────────
        // EF Core sees "CategoryId" and auto-links it to Category.Id
        // (Foreign Key convention: <NavigationPropertyName>Id)
        public int CategoryId { get; set; }

        // ── Navigation Property (many-to-one) ─────────────────────
        // Allows:  product.Category.Name  without writing any SQL JOIN
        public Category Category { get; set; } = null!;

        // ── Navigation Property (one-to-one) ──────────────────────
        public StockLevel? StockLevel { get; set; }

        // ── EF Core 8.0: JSON Column Mapping ──────────────────────
        // ProductMetadata is stored as a JSON string in a single
        // "Metadata" column rather than a separate table.
        // Configured via OwnsOne(..., b => b.ToJson()) in DbContext.
        public ProductMetadata? Metadata { get; set; }
    }

    // ── Owned type stored as JSON column (EF Core 8 feature) ──────
    /// <summary>
    /// Flexible metadata stored as a JSON column in the Products table.
    /// Demonstrates EF Core 8's JSON column mapping feature.
    /// </summary>
    public class ProductMetadata
    {
        public string? Manufacturer { get; set; }
        public string? CountryOfOrigin { get; set; }
        public string? WarrantyPeriod { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
