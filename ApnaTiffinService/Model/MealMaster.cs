using ApnaTiffinServices.Model;
using System.ComponentModel.DataAnnotations;

namespace ApnaTiffinService.Model
{
    public class MealMaster
    {
        public MealMaster()
        {
            MealItems = new HashSet<MealItems>();
        }
        public int Id { get; set; }

        [Required]
        public string MealType { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔥 One Meal → Many MealItems
        public virtual ICollection<MealItems> MealItems { get; set; } 
    }
}