// ============================================================
// Models/Category.cs
// ============================================================
// ORM CONCEPT:
//   This C# class maps 1-to-1 with the database table "Categories".
//   EF Core reads the class name and property names to auto-generate
//   the SQL schema (Code-First approach).
//
//   C# Class        ←──ORM──→   DB Table
//   ──────────────────────────────────────
//   Category                    Categories
//   Category.Id                 Id  (PK, auto-increment)
//   Category.Name               Name (nvarchar)
//   Category.Description        Description (nvarchar, nullable)
//   Category.Products           → NOT a column; it's a navigation
//                                 property EF uses for JOINs (FK rel.)
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace RetailInventory.Models
{
    /// <summary>
    /// Represents a product category in the retail store.
    /// EF Core maps this class to the "Categories" table.
    /// </summary>
    public class Category
    {
        // ── Primary Key ────────────────────────────────────────────
        // EF Core convention: a property named "Id" or "CategoryId"
        // is automatically treated as the Primary Key.
        // SQL: Id INT IDENTITY(1,1) PRIMARY KEY
        public int Id { get; set; }

        // ── Required column ────────────────────────────────────────
        // [Required] maps to NOT NULL in SQL.
        // [MaxLength] maps to nvarchar(100).
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // ── Nullable column ────────────────────────────────────────
        // string? → EF Core generates nvarchar(MAX) NULL
        [MaxLength(500)]
        public string? Description { get; set; }

        // ── Navigation Property ────────────────────────────────────
        // NOT a database column. EF uses this to represent the
        // one-to-many relationship: one Category → many Products.
        // When you query with .Include(c => c.Products), EF
        // generates a JOIN between Categories and Products tables.
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
