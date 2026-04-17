using System;

namespace ApnaTiffinServices.Model
{
    public class CheffMenuSelection
    {
        public int Id { get; set; }

        // 🔹 FK → CheffMaster
        public int CheffMasterId { get; set; }
        public virtual CheffMaster? CheffMaster { get; set; }

        // 🔹 FK → Menu_item
        public int MenuItemId { get; set; }
        public virtual MenuItem? MenuItem { get; set; }

        public int Quantity { get; set; }

        public string? PreparationNote { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }
}