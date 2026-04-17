using ApnaTiffinService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApnaTiffinServices.Model
{
    public class MenuItem
    {
        public MenuItem()
        {
            CheffMenuSelections = new HashSet<CheffMenuSelection>();
            MealItems = new HashSet<MealItems>(); // if you are using schedule module
        }

        public int Id { get; set; }

        // 🔹 FK → Category
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal BaseMealPrice { get; set; }

        public bool isVeg { get; set; }

        public bool isAvailable { get; set; }

        [NotMapped]
        public string base64Data { get; set; }

        public string imageURL { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // ✅ RELATIONS

        // One MenuItem → many Cheff selections
        public virtual ICollection<CheffMenuSelection> CheffMenuSelections { get; set; }

        // Optional (if used in your project)
        public virtual ICollection<MealItems> MealItems { get; set; }
    }
}