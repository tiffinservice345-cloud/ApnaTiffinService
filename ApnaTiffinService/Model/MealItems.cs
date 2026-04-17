using ApnaTiffinServices.Model;

namespace ApnaTiffinService.Model
{
    public class MealItems
    {
        public int Id { get; set; }

        // 🔹 FK → MenuItem
        public int MenuItemId { get; set; }
        public virtual MenuItem? MenuItem { get; set; }

        // 🔹 FK → MealMaster
        public int MealMasterId { get; set; }
        public virtual MealMaster? MealMaster { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}