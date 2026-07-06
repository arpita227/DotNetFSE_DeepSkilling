// ============================================================
// Models/Product.cs
// ============================================================
// ORM CONCEPT — Entity Class (Code-First):
//   EF Core maps each C# property to a SQL Server column.
//   The CategoryId property acts as a Foreign Key that links
//   each product to exactly one category row.
//
//   C# Property    ←──ORM──→   SQL Column
//   ──────────────────────────────────────────────────────
//   Id                         Id         INT PK IDENTITY
//   Name                       Name       NVARCHAR(200) NOT NULL
//   Price                      Price      DECIMAL(18,2) NOT NULL
//   CategoryId                 CategoryId INT FK → Categories(Id)
//   Category                   → navigation property (no column)
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetailStoreDB.Models
{
    /// <summary>
    /// Represents a product sold in the retail store.
    /// Maps to the "Products" table in SQL Server.
    /// </summary>
    public class Product
    {
        // ── Primary Key ────────────────────────────────────────────
        // Convention-based: EF Core recognises "Id" as the PK.
        // SQL: Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL
        public int Id { get; set; }

        // ── Required string column ─────────────────────────────────
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        // ── Decimal monetary column ────────────────────────────────
        // DECIMAL(18,2) avoids floating-point rounding errors for prices.
        // Without [Column(TypeName)], EF defaults to DECIMAL(18,2) on
        // SQL Server anyway — but being explicit is good practice.
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // ── Foreign Key ────────────────────────────────────────────
        // EF Core sees "CategoryId" and automatically wires it to
        // Category.Id — this is the FK Convention:
        //   <NavigationPropertyName>Id  →  FK column
        // SQL: CategoryId INT NOT NULL REFERENCES Categories(Id)
        public int CategoryId { get; set; }

        // ── Navigation Property (many-to-one) ─────────────────────
        // Allows you to write:  product.Category.Name
        // without writing any SQL JOIN yourself.
        // EF Core generates the JOIN when you use .Include(p => p.Category)
        public Category Category { get; set; } = null!;
    }
}
