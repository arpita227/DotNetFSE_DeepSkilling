// ============================================================
// Models/StockLevel.cs
// ============================================================
// ORM CONCEPT:
//   Maps to the "StockLevels" table.
//   Demonstrates a 1-to-1 relationship with Product.
//
//   C# Property       SQL Column
//   ──────────────────────────────────────────────────
//   Id                Id INT PK IDENTITY
//   ProductId         ProductId INT FK (UNIQUE) → Products(Id)
//   QuantityInStock   QuantityInStock INT NOT NULL
//   ReorderLevel      ReorderLevel INT NOT NULL
//   LastRestocked     LastRestocked DATETIME2 NULL
//   Product           (navigation – no column; used for JOIN)
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace RetailInventory.Models
{
    /// <summary>
    /// Tracks the stock quantity for a product.
    /// One StockLevel record exists per Product (1-to-1 relationship).
    /// </summary>
    public class StockLevel
    {
        public int Id { get; set; }

        // ── Foreign Key (1-to-1) ───────────────────────────────────
        // EF Core enforces a unique constraint on ProductId to make
        // this a true 1-to-1 (configured in DbContext via HasIndex).
        public int ProductId { get; set; }

        // ── Navigation Property (back-reference to Product) ────────
        public Product Product { get; set; } = null!;

        // Number of units currently in the warehouse
        public int QuantityInStock { get; set; }

        // When stock drops below this number, trigger a reorder
        public int ReorderLevel { get; set; }

        // Nullable: null means the product has never been restocked
        public DateTime? LastRestocked { get; set; }

        // ── Computed / helper property (not mapped to DB) ─────────
        // [NotMapped] tells EF Core to ignore this property when
        // generating the schema. It is calculated at runtime only.
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public bool NeedsReorder => QuantityInStock <= ReorderLevel;
    }
}
