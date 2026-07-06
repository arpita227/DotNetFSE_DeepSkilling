// ============================================================
// Models/Category.cs
// ============================================================
// ORM CONCEPT — Entity Class (Code-First):
//   This C# class is the "source of truth" for the DB schema.
//   EF Core reads the class at startup and creates / validates
//   the corresponding SQL table automatically.
//
//   C# Class Property   ←──ORM──→   SQL Column
//   ─────────────────────────────────────────────
//   Id                              Id   INT PK IDENTITY(1,1)
//   Name                            Name NVARCHAR(100) NOT NULL
//   Products                        → NOT a column; a navigation
//                                     property EF uses to build JOINs
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace RetailStoreDB.Models
{
    /// <summary>
    /// Represents a product category (e.g. Electronics, Clothing).
    /// Maps to the "Categories" table in SQL Server.
    /// </summary>
    public class Category
    {
        // ── Primary Key ────────────────────────────────────────────
        // EF Core convention: property named "Id" → PRIMARY KEY.
        // SQL: Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL
        public int Id { get; set; }

        // ── Required column ────────────────────────────────────────
        // [Required]  → NOT NULL constraint in SQL
        // [MaxLength] → NVARCHAR(100) instead of NVARCHAR(MAX)
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // ── Navigation Property (one-to-many) ──────────────────────
        // NOT stored in the DB. EF Core uses this collection to
        // represent: "one Category has many Products".
        // Usage:  category.Products  (populated via .Include())
        // SQL:    JOIN Products ON Products.CategoryId = Categories.Id
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
